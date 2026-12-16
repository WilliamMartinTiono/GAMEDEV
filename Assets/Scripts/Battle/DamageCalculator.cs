using System;
using Lexoria.Characters;
using Lexoria.Puzzle;

namespace Lexoria.Battle
{
    /// <summary>What the player spelled, reduced to the numbers damage needs.</summary>
    public struct WordCast
    {
        public string Word;
        public int LetterCount;
        public int LetterSum;
        public bool HasHardLetter;
        public int AmberCount;
        public int CursedCount;
        public int RubyCount;
        public int EmeraldCount;
        public WordCategory Category;
    }

    public struct DamageResult
    {
        public int BaseDamage;
        public float LengthMultiplier;
        public float TotalMultiplier;
        public bool CategorySpark;
        public bool Critical;
        public bool Weakness;
        public float ComboMultiplier;
        public int ArmourBlocked;
        public int Final;
        public int PounceDamage;
        public bool Pierced;
    }

    /// <summary>
    /// Word damage rules:
    /// base = letter values x length multiplier x 3 (CAT 12, STONE 23, FOREST 42);
    /// then Category Spark x1.15, critical x1.5 (J, K, Qu, X, Z), Amber +25% each, Ruby +50% each,
    /// cursed tiles x0.75 each, Ink Streak +20% per step after the first (max x2),
    /// boss weakness x1.5; the combined multiplier is capped at x6; armour is
    /// subtracted last and a valid word always deals at least 1.
    /// </summary>
    public static class DamageCalculator
    {
        public const float BaseScale = 3f;
        public const float CategorySparkBonus = 1.15f;
        public const float CriticalMultiplier = 1.5f;
        public const float AmberBonusPerGem = 0.25f;
        public const float CursedPenaltyPerTile = 0.75f;
        public const float RubyBonusPerGem = 0.5f;
        public const float EmeraldHealShare = 0.08f;
        public const float ComboStepBonus = 0.2f;
        public const float ComboMax = 2f;
        public const float WeaknessMultiplier = 1.5f;
        public const float MultiplierCap = 6f;

        /// <summary>Higher cap used only when a Burst or Secret Word bonus is in play.</summary>
        public const float BonusMultiplierCap = 8f;
        public const int StreakMinimumLetters = 5;

        public static float LengthMultiplier(int letterCount)
        {
            if (letterCount <= 3)
            {
                return 1f;
            }

            switch (letterCount)
            {
                case 4:
                    return 1.25f;
                case 5:
                    return 1.5f;
                case 6:
                    return 2f;
                case 7:
                    return 2.5f;
                case 8:
                    return 3f;
                default:
                    // Long words keep paying off: +0.5 per extra letter, up to x5 at 12+.
                    return Math.Min(5f, 3f + 0.5f * (letterCount - 8));
            }
        }

        /// <summary>Streak after this word: long or category words extend it, others reset it.</summary>
        public static int NextStreak(int currentStreak, WordCast cast)
        {
            return cast.LetterCount >= StreakMinimumLetters || cast.Category != WordCategory.None ? currentStreak + 1 : 0;
        }

        public static float ComboMultiplierFor(int streak)
        {
            if (streak < 2)
            {
                return 1f;
            }

            return Math.Min(ComboMax, 1f + ComboStepBonus * (streak - 1));
        }

        public static int RoundHalfAway(float value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }

        /// <param name="bonusMultiplier">Burst, Secret Word and Weaken factors, applied before the cap.</param>
        public static DamageResult Calculate(WordCast cast, int streakAfterCast, CharacterData guardian, WordCategory weakCategory, int armour, float bonusMultiplier = 1f)
        {
            var result = new DamageResult
            {
                LengthMultiplier = LengthMultiplier(cast.LetterCount)
            };

            float baseDamage = cast.LetterSum * result.LengthMultiplier * BaseScale;
            result.BaseDamage = Math.Max(1, RoundHalfAway(baseDamage));

            bool guardianMatches = guardian != null && cast.Category != WordCategory.None && guardian.GuardianCategory == cast.Category;

            float multiplier = 1f;
            if (cast.Category != WordCategory.None)
            {
                result.CategorySpark = true;
                multiplier *= CategorySparkBonus;
            }

            result.Critical = cast.HasHardLetter || (guardianMatches && guardian.GuardianBonus == GuardianBonus.Critical);
            if (result.Critical)
            {
                multiplier *= CriticalMultiplier;
            }

            if (cast.AmberCount > 0)
            {
                multiplier *= 1f + AmberBonusPerGem * cast.AmberCount;
            }

            if (cast.RubyCount > 0)
            {
                multiplier *= 1f + RubyBonusPerGem * cast.RubyCount;
            }

            if (cast.CursedCount > 0)
            {
                multiplier *= (float)Math.Pow(CursedPenaltyPerTile, cast.CursedCount);
            }

            result.ComboMultiplier = ComboMultiplierFor(streakAfterCast);
            multiplier *= result.ComboMultiplier;

            result.Weakness = weakCategory != WordCategory.None && cast.Category == weakCategory;
            if (result.Weakness)
            {
                multiplier *= WeaknessMultiplier;
            }

            multiplier *= Math.Max(0f, bonusMultiplier);
            result.TotalMultiplier = Math.Min(multiplier, bonusMultiplier > 1f ? BonusMultiplierCap : MultiplierCap);

            int raw = Math.Max(1, RoundHalfAway(baseDamage * result.TotalMultiplier));
            bool pierce = guardianMatches && guardian.GuardianBonus == GuardianBonus.Pierce;
            result.Pierced = pierce && armour > 0;
            int final = Math.Max(1, raw - (pierce ? 0 : Math.Max(0, armour)));
            result.ArmourBlocked = raw - final;
            result.Final = final;

            if (guardianMatches && guardian.GuardianBonus == GuardianBonus.Pounce)
            {
                result.PounceDamage = Math.Max(1, RoundHalfAway(final * guardian.GuardianAmount));
            }

            return result;
        }
    }
}

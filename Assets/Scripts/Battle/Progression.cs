using System;

namespace Lexoria.Battle
{
    /// <summary>
    /// Hero EXP and level. Every win gives EXP (a tenth of the damage dealt, plus a
    /// boss bonus); every level adds 10 max HP, from 100 at level 1 to 190 at level 10.
    /// A typical first playthrough reaches about level 2 after Chapter 1 and level 9-10 by the final boss.
    /// </summary>
    public static class Progression
    {
        public const int BaseHp = 100;
        public const int HpPerLevel = 10;
        public const int ExpPerLevel = 60;
        public const int MaxLevel = 10;
        public const int BossExpBonus = 40;

        public static int Level(int exp)
        {
            return Math.Min(MaxLevel, 1 + Math.Max(0, exp) / ExpPerLevel);
        }

        public static int MaxHp(int exp)
        {
            return BaseHp + HpPerLevel * (Level(exp) - 1);
        }

        /// <summary>EXP still needed for the next level (0 at the level cap).</summary>
        public static int ExpToNext(int exp)
        {
            return Level(exp) >= MaxLevel ? 0 : ExpPerLevel - Math.Max(0, exp) % ExpPerLevel;
        }

        public static int ExpForWin(BattleStats stats, bool boss)
        {
            int fromDamage = stats != null ? stats.TotalDamage / 10 : 0;
            return Math.Max(5, fromDamage) + (boss ? BossExpBonus : 0);
        }
    }
}

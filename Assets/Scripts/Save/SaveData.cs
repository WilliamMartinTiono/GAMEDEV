using System;
using System.Collections.Generic;

namespace Lexoria.Save
{
    /// <summary>Everything written to disk. JsonUtility friendly (public fields only).</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        public const int ChapterCount = 5;
        public const int MaxPotions = 3;

        public int Version = CurrentVersion;

        /// <summary>Highest playable chapter, 1-based. Chapter 1 is always open.</summary>
        public int UnlockedChapter = 1;

        /// <summary>Cleared flag per chapter (index 0 = chapter 1).</summary>
        public bool[] ChapterCleared = new bool[ChapterCount];

        /// <summary>Best single-word damage per chapter.</summary>
        public int[] ChapterBestDamage = new int[ChapterCount];

        /// <summary>The prologue plays once per save; replays of chapter 1 skip it.</summary>
        public bool PrologueSeen;

        // ---- Checkpoint: the chapter run in progress (Continue on the main menu) ----
        public bool HasRun;
        public int RunChapter;
        public int RunBattle;
        public int RunHeroHp;
        public List<string> RunStory = new List<string>();

        // ---- Hero progression ----
        public int Exp;

        /// <summary>Soup potions from Bram's Hearty Feast, carried between battles.</summary>
        public int Potions;

        // ---- Learning, tutorial and achievements ----
        public List<string> LearnedWords = new List<string>();
        public List<string> Achievements = new List<string>();
        public List<string> TipsSeen = new List<string>();
        public bool TutorialDone;
        public int WordsSpelled;
        public int LongestWord;
        public int SecretWordsFound;
        public int BurstsUsed;
        public string DailyDate = string.Empty;
        public int DailyWordsFound;
        public bool GameCompleted;

        public SettingsData Settings = new SettingsData();

        public void Sanitize()
        {
            if (ChapterCleared == null || ChapterCleared.Length != ChapterCount)
            {
                var cleared = new bool[ChapterCount];
                if (ChapterCleared != null)
                {
                    Array.Copy(ChapterCleared, cleared, Math.Min(ChapterCleared.Length, ChapterCount));
                }

                ChapterCleared = cleared;
            }

            if (ChapterBestDamage == null || ChapterBestDamage.Length != ChapterCount)
            {
                var best = new int[ChapterCount];
                if (ChapterBestDamage != null)
                {
                    Array.Copy(ChapterBestDamage, best, Math.Min(ChapterBestDamage.Length, ChapterCount));
                }

                ChapterBestDamage = best;
            }

            UnlockedChapter = Math.Max(1, Math.Min(ChapterCount, UnlockedChapter));
            RunStory = RunStory ?? new List<string>();
            LearnedWords = LearnedWords ?? new List<string>();
            Achievements = Achievements ?? new List<string>();
            TipsSeen = TipsSeen ?? new List<string>();
            DailyDate = DailyDate ?? string.Empty;
            Exp = Math.Max(0, Exp);
            Potions = Math.Max(0, Math.Min(MaxPotions, Potions));
            RunChapter = Math.Max(0, Math.Min(ChapterCount - 1, RunChapter));
            RunBattle = Math.Max(0, RunBattle);
            if (Settings == null)
            {
                Settings = new SettingsData();
            }

            Settings.Sanitize();
            Version = CurrentVersion;
        }
    }

    [Serializable]
    public sealed class SettingsData
    {
        public float MusicVolume = 0.7f;
        public float SfxVolume = 0.8f;

        /// <summary>0 = English, 1 = Indonesian (Lexoria.Utilities.GameLanguage). New saves start in Indonesian.</summary>
        public int Language = 1;

        /// <summary>Relaxed Mode: no turn timer.</summary>
        public bool RelaxedMode;

        /// <summary>Story and tutorial text size: 0 normal, 1 large, 2 extra large.</summary>
        public int TextSize;

        /// <summary>Story typewriter speed: 0 slow, 1 normal, 2 fast, 3 instant.</summary>
        public int TextSpeed = 1;

        public bool Fullscreen = true;

        /// <summary>Index into DisplaySettings.AvailableSizes(); -1 keeps the native resolution.</summary>
        public int ResolutionIndex = -1;

        public bool VSync = true;

        /// <summary>Show the How to Play guide each time a chapter run starts or continues.</summary>
        public bool ShowGuide = true;

        public void Sanitize()
        {
            MusicVolume = Clamp01(MusicVolume);
            SfxVolume = Clamp01(SfxVolume);
            Language = Language == 1 ? 1 : 0;
            TextSize = Math.Max(0, Math.Min(2, TextSize));
            TextSpeed = Math.Max(0, Math.Min(3, TextSpeed));
            ResolutionIndex = Math.Max(-1, ResolutionIndex);
        }

        public float TextScale => 1f + 0.15f * TextSize;

        /// <summary>Typewriter characters per second (0 = instant).</summary>
        public float CharactersPerSecond => TextSpeed == 0 ? 25f : TextSpeed == 1 ? 45f : TextSpeed == 2 ? 90f : 0f;

        private static float Clamp01(float value)
        {
            return float.IsNaN(value) ? 0.5f : Math.Max(0f, Math.Min(1f, value));
        }
    }
}

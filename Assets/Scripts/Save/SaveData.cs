using System;

namespace Lexoria.Save
{
    /// <summary>Everything written to disk. JsonUtility friendly (public fields only).</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        public const int ChapterCount = 5;

        public int Version = CurrentVersion;

        /// <summary>Highest playable chapter, 1-based. Chapter 1 is always open.</summary>
        public int UnlockedChapter = 1;

        /// <summary>Cleared flag per chapter (index 0 = chapter 1).</summary>
        public bool[] ChapterCleared = new bool[ChapterCount];

        /// <summary>Best single-word damage per chapter.</summary>
        public int[] ChapterBestDamage = new int[ChapterCount];

        /// <summary>The prologue plays once per save; replays of chapter 1 skip it.</summary>
        public bool PrologueSeen;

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

        /// <summary>0 = English, 1 = Indonesian (Lexoria.Utilities.GameLanguage).</summary>
        public int Language;

        public void Sanitize()
        {
            MusicVolume = Clamp01(MusicVolume);
            SfxVolume = Clamp01(SfxVolume);
            Language = Language == 1 ? 1 : 0;
        }

        private static float Clamp01(float value)
        {
            return float.IsNaN(value) ? 0.5f : Math.Max(0f, Math.Min(1f, value));
        }
    }
}

using System;
using System.IO;
using Lexoria.Save;
using Lexoria.Utilities;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// Loads and writes the save file (chapter progress, unlocks, settings,
    /// volume, language). Writes go to a temp file first, then replace the
    /// real one, so a crash mid-write never corrupts progress.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SaveManager : ManagerBase<SaveManager>
    {
        private const string FileName = "lexoria_save.json";

        public SaveData Data { get; private set; }

        public event Action SettingsChanged;
        public event Action ProgressChanged;

        private string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        protected override void OnInitialize()
        {
            Load();
            Loc.Language = (GameLanguage)Data.Settings.Language;
            DisplaySettings.Apply(Data.Settings);
        }

        public void Load()
        {
            Data = null;
            try
            {
                if (File.Exists(FilePath))
                {
                    Data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Lexoria] Save file could not be read, starting fresh. {exception.Message}");
                Data = null;
            }

            if (Data == null)
            {
                Data = new SaveData();
            }

            Data.Sanitize();
        }

        public void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(Data, true);
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, json);
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }

                File.Move(temp, FilePath);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Lexoria] Save failed: {exception.Message}");
            }
        }

        // ---------------- Progress ----------------

        public bool IsChapterUnlocked(int chapterNumber)
        {
            return chapterNumber >= 1 && chapterNumber <= Data.UnlockedChapter;
        }

        public bool IsChapterCleared(int chapterNumber)
        {
            int index = chapterNumber - 1;
            return index >= 0 && index < Data.ChapterCleared.Length && Data.ChapterCleared[index];
        }

        /// <summary>Marks a chapter cleared and opens the next one. Returns true if a new chapter opened.</summary>
        public bool CompleteChapter(int chapterNumber, int bestDamage)
        {
            int index = chapterNumber - 1;
            if (index < 0 || index >= Data.ChapterCleared.Length)
            {
                return false;
            }

            Data.ChapterCleared[index] = true;
            Data.ChapterBestDamage[index] = Math.Max(Data.ChapterBestDamage[index], bestDamage);
            bool unlocked = false;
            int next = Math.Min(SaveData.ChapterCount, chapterNumber + 1);
            if (next > Data.UnlockedChapter)
            {
                Data.UnlockedChapter = next;
                unlocked = true;
            }

            Save();
            ProgressChanged?.Invoke();
            return unlocked;
        }

        public void RecordBestDamage(int chapterNumber, int damage)
        {
            int index = chapterNumber - 1;
            if (index >= 0 && index < Data.ChapterBestDamage.Length && damage > Data.ChapterBestDamage[index])
            {
                Data.ChapterBestDamage[index] = damage;
            }
        }

        public void ResetProgress()
        {
            SettingsData settings = Data.Settings;
            Data = new SaveData { Settings = settings };
            Data.Sanitize();
            Save();
            ProgressChanged?.Invoke();
        }

        // ---------------- Settings ----------------

        public void SetMusicVolume(float value)
        {
            Data.Settings.MusicVolume = Mathf.Clamp01(value);
            SettingsChanged?.Invoke();
        }

        public void SetSfxVolume(float value)
        {
            Data.Settings.SfxVolume = Mathf.Clamp01(value);
            SettingsChanged?.Invoke();
        }

        /// <summary>Saves the settings and tells listeners (story text size and speed, display).</summary>
        public void NotifySettingsChanged()
        {
            Save();
            SettingsChanged?.Invoke();
        }

        public void SetLanguage(GameLanguage language)
        {
            Data.Settings.Language = (int)language;
            Loc.Language = language;
            Save();
            SettingsChanged?.Invoke();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && Data != null)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            if (Data != null)
            {
                Save();
            }
        }
    }
}

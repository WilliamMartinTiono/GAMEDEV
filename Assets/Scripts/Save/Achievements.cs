using System;
using System.Collections.Generic;
using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Utilities;

namespace Lexoria.Save
{
    /// <summary>
    /// Local achievements. Most are read from the counters in <see cref="SaveData"/>;
    /// a few ("streak_3", "potion") are unlocked directly by the battle.
    /// Names and descriptions live in Loc as "ach.{id}" and "ach.{id}.desc".
    /// </summary>
    public static class Achievements
    {
        public static readonly string[] All =
        {
            "first_word", "words_100", "long_7", "long_10", "secret_1", "secret_10", "burst_1",
            "streak_3", "learned_50", "learned_200", "potion", "daily_1", "chapter_1", "level_5", "level_10", "complete"
        };

        /// <summary>True when the counters in <paramref name="data"/> meet the goal of <paramref name="id"/>.</summary>
        public static bool IsMet(string id, SaveData data)
        {
            switch (id)
            {
                case "first_word": return data.WordsSpelled >= 1;
                case "words_100": return data.WordsSpelled >= 100;
                case "long_7": return data.LongestWord >= 7;
                case "long_10": return data.LongestWord >= 10;
                case "secret_1": return data.SecretWordsFound >= 1;
                case "secret_10": return data.SecretWordsFound >= 10;
                case "burst_1": return data.BurstsUsed >= 1;
                case "learned_50": return data.LearnedWords.Count >= 50;
                case "learned_200": return data.LearnedWords.Count >= 200;
                case "daily_1": return data.DailyWordsFound >= 1;
                case "chapter_1": return data.ChapterCleared.Length > 0 && data.ChapterCleared[0];
                case "level_5": return Progression.Level(data.Exp) >= 5;
                case "level_10": return Progression.Level(data.Exp) >= Progression.MaxLevel;
                case "complete": return data.GameCompleted;
                default: return false;
            }
        }

        /// <summary>Unlocks every achievement whose goal is met; returns the ids unlocked now.</summary>
        public static List<string> Evaluate(SaveData data)
        {
            var unlocked = new List<string>();
            if (data == null)
            {
                return unlocked;
            }

            foreach (string id in All)
            {
                if (!data.Achievements.Contains(id) && IsMet(id, data))
                {
                    data.Achievements.Add(id);
                    unlocked.Add(id);
                }
            }

            return unlocked;
        }

        /// <summary>Checks the save, then announces anything new with a toast and a jingle.</summary>
        public static void CheckAndAnnounce()
        {
            if (!SaveManager.Exists)
            {
                return;
            }

            Announce(Evaluate(SaveManager.Instance.Data));
        }

        /// <summary>Unlocks an achievement that is not driven by a counter.</summary>
        public static void Unlock(string id)
        {
            if (!SaveManager.Exists || Array.IndexOf(All, id) < 0)
            {
                return;
            }

            SaveData data = SaveManager.Instance.Data;
            if (data.Achievements.Contains(id))
            {
                return;
            }

            data.Achievements.Add(id);
            Announce(new List<string> { id });
        }

        private static void Announce(List<string> ids)
        {
            if (ids.Count == 0)
            {
                return;
            }

            var names = new List<string>();
            foreach (string id in ids)
            {
                names.Add(Loc.Get("ach." + id));
            }

            if (UIManager.Exists)
            {
                UIManager.Instance.ShowToast(Loc.Format("ach.unlocked", string.Join(", ", names)), 2.4f);
            }

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(SfxId.Achievement);
            }
        }
    }
}

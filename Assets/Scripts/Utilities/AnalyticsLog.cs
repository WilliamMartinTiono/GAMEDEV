using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Lexoria.Utilities
{
    /// <summary>
    /// Local play log for balancing: one JSON line per finished battle, appended to
    /// analytics.jsonl in Application.persistentDataPath. Nothing leaves the device.
    /// </summary>
    public static class AnalyticsLog
    {
        public const string FileName = "analytics.jsonl";
        private const long MaxBytes = 2 * 1024 * 1024;

        public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public static void LogBattle(int chapter, int battle, string enemy, bool won, int turns, int words, int damage, string bestWord, int heroHp, int heroMaxHp, int level, bool relaxed)
        {
            string line = BuildLine(DateTime.Now, chapter, battle, enemy, won, turns, words, damage, bestWord, heroHp, heroMaxHp, level, relaxed);
            try
            {
                var file = new FileInfo(FilePath);
                if (file.Exists && file.Length > MaxBytes)
                {
                    // Keep the log small: start over once it passes 2 MB.
                    file.Delete();
                }

                File.AppendAllText(FilePath, line + "\n", Encoding.UTF8);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Lexoria] Analytics log could not be written. {exception.Message}");
            }
        }

        public static string BuildLine(DateTime time, int chapter, int battle, string enemy, bool won, int turns, int words, int damage, string bestWord, int heroHp, int heroMaxHp, int level, bool relaxed)
        {
            var sb = new StringBuilder(200);
            sb.Append('{');
            Field(sb, "time", time.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), true);
            Field(sb, "chapter", chapter);
            Field(sb, "battle", battle);
            Field(sb, "enemy", enemy);
            Field(sb, "result", won ? "win" : "loss");
            Field(sb, "turns", turns);
            Field(sb, "words", words);
            Field(sb, "damage", damage);
            Field(sb, "bestWord", bestWord);
            Field(sb, "heroHp", heroHp);
            Field(sb, "heroMaxHp", heroMaxHp);
            Field(sb, "level", level);
            sb.Append(",\"relaxed\":").Append(relaxed ? "true" : "false");
            sb.Append('}');
            return sb.ToString();
        }

        private static void Field(StringBuilder sb, string name, int value)
        {
            sb.Append(",\"").Append(name).Append("\":").Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void Field(StringBuilder sb, string name, string value, bool first = false)
        {
            if (!first)
            {
                sb.Append(',');
            }

            sb.Append('"').Append(name).Append("\":\"");
            foreach (char c in value ?? string.Empty)
            {
                if (c == '"' || c == '\\')
                {
                    sb.Append('\\').Append(c);
                }
                else if (c >= ' ')
                {
                    sb.Append(c);
                }
            }

            sb.Append('"');
        }
    }
}

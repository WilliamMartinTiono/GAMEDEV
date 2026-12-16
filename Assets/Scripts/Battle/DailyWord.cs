using System;

namespace Lexoria.Battle
{
    /// <summary>
    /// The daily secret word: until it is found, the first secret word of each
    /// battle that day is picked from a seed made from the date, so everyone
    /// playing on the same day hunts the same word. Finding it gives bonus EXP.
    /// </summary>
    public static class DailyWord
    {
        public const int BonusExp = 50;

        public static string Today()
        {
            return DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>A stable, non-zero seed for a "yyyy-MM-dd" date.</summary>
        public static int Seed(string date)
        {
            unchecked
            {
                int hash = (int)2166136261;
                foreach (char c in date ?? string.Empty)
                {
                    hash = (hash ^ c) * 16777619;
                }

                return hash == 0 ? 1 : hash;
            }
        }

        /// <summary>True while today's daily word has not been found yet.</summary>
        public static bool Available(string lastFoundDate, string today)
        {
            return !string.Equals(lastFoundDate, today, StringComparison.Ordinal);
        }
    }
}

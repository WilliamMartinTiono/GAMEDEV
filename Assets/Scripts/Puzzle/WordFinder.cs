using System.Collections.Generic;

namespace Lexoria.Puzzle
{
    /// <summary>
    /// Finds a word that can be spelled from the letters on the board (any tiles,
    /// as the board allows; the Qu tile spells "qu"). Used by the Hint button.
    /// </summary>
    public static class WordFinder
    {
        /// <summary>
        /// The longest word in <paramref name="words"/> (ties: the first found) that the
        /// tile letters can spell, between <paramref name="minLength"/> and <paramref name="maxLength"/> letters.
        /// </summary>
        public static string FindLongest(IEnumerable<string> words, IList<string> tileLetters, int minLength, int maxLength)
        {
            var available = new Dictionary<string, int>();
            foreach (string letter in tileLetters)
            {
                if (string.IsNullOrEmpty(letter))
                {
                    continue;
                }

                string key = letter.ToLowerInvariant();
                available[key] = available.TryGetValue(key, out int n) ? n + 1 : 1;
            }

            var used = new Dictionary<string, int>();
            string best = null;
            foreach (string word in words)
            {
                if (word == null || word.Length < minLength || word.Length > maxLength || (best != null && word.Length <= best.Length))
                {
                    continue;
                }

                if (CanSpell(word, available, used))
                {
                    best = word;
                }
            }

            return best;
        }

        public static bool CanSpell(string word, Dictionary<string, int> available, Dictionary<string, int> scratch)
        {
            scratch.Clear();
            for (int i = 0; i < word.Length; i++)
            {
                string key;
                if (word[i] == 'q')
                {
                    if (i + 1 >= word.Length || word[i + 1] != 'u')
                    {
                        return false;
                    }

                    key = "qu";
                    i++;
                }
                else
                {
                    key = word[i].ToString();
                }

                int have = available.TryGetValue(key, out int n) ? n : 0;
                int taken = scratch.TryGetValue(key, out int t) ? t : 0;
                if (taken >= have)
                {
                    return false;
                }

                scratch[key] = taken + 1;
            }

            return true;
        }
    }
}

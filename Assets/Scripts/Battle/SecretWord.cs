using System;
using System.Collections.Generic;
using System.Text;
using Lexoria.Puzzle;
using Lexoria.Utilities;

namespace Lexoria.Battle
{
    /// <summary>
    /// One hidden word per battle. The first letter is shown at the start and one
    /// more letter is revealed every turn; spelling it is worth a big reward.
    /// </summary>
    public sealed class SecretWord
    {
        public const int MinLength = 4;
        public const int MaxLength = 6;
        public const float DamageMultiplier = 2f;
        public const float HealShare = 0.2f;

        public SecretWord(string word, WordCategory category)
        {
            Word = word.ToLowerInvariant();
            Category = category;
            Revealed = 1;
        }

        public string Word { get; }
        public WordCategory Category { get; }
        public int Revealed { get; private set; }
        public bool Found { get; private set; }

        /// <summary>Reveals one more letter, always keeping at least one hidden.</summary>
        public void RevealNext()
        {
            Revealed = Math.Min(Word.Length - 1, Revealed + 1);
        }

        public bool TryMatch(string word)
        {
            if (Found || string.IsNullOrEmpty(word) || !string.Equals(word, Word, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Found = true;
            Revealed = Word.Length;
            return true;
        }

        /// <summary>"B R _ _ _" style text for the HUD.</summary>
        public string Masked
        {
            get
            {
                var builder = new StringBuilder(Word.Length * 2);
                for (int i = 0; i < Word.Length; i++)
                {
                    if (i > 0)
                    {
                        builder.Append(' ');
                    }

                    builder.Append(i < Revealed ? char.ToUpperInvariant(Word[i]) : '_');
                }

                return builder.ToString();
            }
        }

        /// <summary>
        /// Picks a word of <see cref="MinLength"/>-<see cref="MaxLength"/> plain letters (no Q, which
        /// only exists as the Qu tile) that passes <paramref name="isValid"/>. Returns null if none fits.
        /// </summary>
        public static string Pick(IEnumerable<string> pool, SeededRandom random, Func<string, bool> isValid)
        {
            var candidates = new List<string>();
            foreach (string raw in pool)
            {
                if (string.IsNullOrEmpty(raw) || raw.Length < MinLength || raw.Length > MaxLength)
                {
                    continue;
                }

                string word = raw.ToLowerInvariant();
                if (IsPlain(word) && (isValid == null || isValid(word)))
                {
                    candidates.Add(word);
                }
            }

            return candidates.Count == 0 ? null : candidates[random.NextInt(0, candidates.Count)];
        }

        private static bool IsPlain(string word)
        {
            foreach (char c in word)
            {
                if (c < 'a' || c > 'z' || c == 'q')
                {
                    return false;
                }
            }

            return true;
        }
    }
}

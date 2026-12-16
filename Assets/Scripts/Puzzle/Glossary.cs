using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lexoria.Puzzle
{
    /// <summary>
    /// English to Indonesian meanings (Resources/Dictionary/glossary.txt, "word=arti" per line).
    /// Shown after a word is spelled and in the Dictionary scene.
    /// </summary>
    public static class Glossary
    {
        public const string ResourcePath = "Dictionary/glossary";

        private static Dictionary<string, string> _meanings;

        public static int Count
        {
            get
            {
                EnsureLoaded();
                return _meanings.Count;
            }
        }

        public static IEnumerable<string> Words
        {
            get
            {
                EnsureLoaded();
                return _meanings.Keys;
            }
        }

        public static bool TryGetMeaning(string word, out string meaning)
        {
            meaning = null;
            if (string.IsNullOrEmpty(word))
            {
                return false;
            }

            EnsureLoaded();
            return _meanings.TryGetValue(word.ToLowerInvariant(), out meaning);
        }

        private static void EnsureLoaded()
        {
            if (_meanings != null)
            {
                return;
            }

            var asset = Resources.Load<TextAsset>(ResourcePath);
            _meanings = Parse(asset != null ? asset.text : string.Empty);
        }

        /// <summary>Parses "word=meaning" lines; blank lines and lines starting with # are skipped.</summary>
        public static Dictionary<string, string> Parse(string text)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(text))
            {
                return result;
            }

            foreach (string raw in text.Split('\n'))
            {
                string line = raw.Trim();
                int split = line.IndexOf('=');
                if (line.Length == 0 || line[0] == '#' || split <= 0 || split == line.Length - 1)
                {
                    continue;
                }

                result[line.Substring(0, split).Trim().ToLowerInvariant()] = line.Substring(split + 1).Trim();
            }

            return result;
        }
    }
}

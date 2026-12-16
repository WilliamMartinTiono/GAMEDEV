using System;
using System.Collections;
using System.Collections.Generic;
using Lexoria.Puzzle;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// The valid-word list: SCOWL size 60 (Resources/Dictionary/words.txt)
    /// plus every curated category word. Parsed over several frames so the
    /// Loading screen keeps animating.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DictionaryManager : ManagerBase<DictionaryManager>
    {
        public const string DefaultResourcePath = "Dictionary/words";
        public const int MinimumWordLength = 3;

        /// <summary>School-friendly filter: words listed here are never accepted.</summary>
        public const string BlockedResourcePath = "Dictionary/blocked";

        [Tooltip("Lines parsed per frame while loading.")]
        [Min(1000)]
        [SerializeField] private int _wordsPerFrame = 20000;

        private readonly HashSet<string> _words = new HashSet<string>(StringComparer.Ordinal);

        public bool IsReady { get; private set; }
        public float Progress { get; private set; }
        public int Count => _words.Count;

        /// <summary>Every accepted word (lower case).</summary>
        public IEnumerable<string> Words => _words;

        protected override void OnInitialize()
        {
            StartCoroutine(LoadRoutine());
        }

        private IEnumerator LoadRoutine()
        {
            IsReady = false;
            Progress = 0f;
            yield return null;

            WordDatabase database = ResourceManager.Exists ? ResourceManager.Instance.Words : null;
            TextAsset asset = database != null && database.Dictionary != null ? database.Dictionary : Resources.Load<TextAsset>(DefaultResourcePath);
            if (asset == null)
            {
                Debug.LogError("[Lexoria] Dictionary text asset is missing (Resources/Dictionary/words.txt).");
            }
            else
            {
                string text = asset.text;
                int length = text.Length;
                int start = 0;
                int parsed = 0;
                while (start < length)
                {
                    int end = text.IndexOf('\n', start);
                    if (end < 0)
                    {
                        end = length;
                    }

                    int wordEnd = end;
                    if (wordEnd > start && text[wordEnd - 1] == '\r')
                    {
                        wordEnd--;
                    }

                    if (wordEnd - start >= MinimumWordLength)
                    {
                        _words.Add(text.Substring(start, wordEnd - start).ToLowerInvariant());
                    }

                    start = end + 1;
                    parsed++;
                    if (parsed % _wordsPerFrame == 0)
                    {
                        Progress = Mathf.Clamp01(start / (float)length) * 0.95f;
                        yield return null;
                    }
                }
            }

            if (database != null)
            {
                foreach (string word in database.AllCategoryWords())
                {
                    if (word.Length >= MinimumWordLength)
                    {
                        _words.Add(word);
                    }
                }
            }

            TextAsset blocked = Resources.Load<TextAsset>(BlockedResourcePath);
            if (blocked != null)
            {
                foreach (string raw in blocked.text.Split('\n'))
                {
                    string word = raw.Trim().ToLowerInvariant();
                    if (word.Length > 0 && word[0] != '#')
                    {
                        _words.Remove(word);
                    }
                }
            }

            Progress = 1f;
            IsReady = true;
            Debug.Log($"[Lexoria] Dictionary ready: {_words.Count} words.");
        }

        public bool IsValid(string word)
        {
            if (!IsReady || string.IsNullOrEmpty(word) || word.Length < MinimumWordLength)
            {
                return false;
            }

            return _words.Contains(word.ToLowerInvariant());
        }
    }
}

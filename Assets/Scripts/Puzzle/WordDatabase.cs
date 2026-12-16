using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lexoria.Puzzle
{
    public enum WordCategory
    {
        None = 0,
        Animals = 1,
        CountriesPlaces = 2,
        FoodDrinks = 3,
        ColorsNature = 4,
        BodyParts = 5,
        Grammar = 6,
        RPGThemes = 7
    }

    [Serializable]
    public sealed class CategoryWordList
    {
        [SerializeField] private WordCategory _category;
        [SerializeField] private List<string> _words = new List<string>();

        public CategoryWordList()
        {
        }

        public CategoryWordList(WordCategory category, IEnumerable<string> words)
        {
            _category = category;
            _words = new List<string>(words);
        }

        public WordCategory Category => _category;
        public IReadOnlyList<string> Words => _words;
    }

    /// <summary>
    /// Curated category words (Category Spark, Guardian bonuses, boss
    /// weaknesses). The general dictionary lives in Resources/Dictionary and is
    /// loaded by the DictionaryManager; every category word is also valid.
    /// </summary>
    [CreateAssetMenu(fileName = "WordDatabase", menuName = "Lexoria/Word Database", order = 11)]
    public sealed class WordDatabase : ScriptableObject
    {
        [SerializeField] private TextAsset _dictionary;
        [SerializeField] private List<CategoryWordList> _categories = new List<CategoryWordList>();

        [NonSerialized] private Dictionary<string, WordCategory> _lookup;

        public TextAsset Dictionary => _dictionary;
        public IReadOnlyList<CategoryWordList> Categories => _categories;

        public WordCategory GetCategory(string word)
        {
            if (string.IsNullOrEmpty(word))
            {
                return WordCategory.None;
            }

            EnsureLookup();
            return _lookup.TryGetValue(word.ToLowerInvariant(), out WordCategory category) ? category : WordCategory.None;
        }

        public IEnumerable<string> AllCategoryWords()
        {
            EnsureLookup();
            return _lookup.Keys;
        }

        private void EnsureLookup()
        {
            if (_lookup != null)
            {
                return;
            }

            _lookup = new Dictionary<string, WordCategory>(StringComparer.Ordinal);
            foreach (CategoryWordList list in _categories)
            {
                if (list == null)
                {
                    continue;
                }

                foreach (string raw in list.Words)
                {
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        continue;
                    }

                    string word = raw.Trim().ToLowerInvariant();
                    if (!_lookup.ContainsKey(word))
                    {
                        _lookup.Add(word, list.Category);
                    }
                }
            }
        }

        private void OnValidate()
        {
            _lookup = null;
        }

#if UNITY_EDITOR
        public void EditorSetup(TextAsset dictionary, List<CategoryWordList> categories)
        {
            _dictionary = dictionary;
            _categories = categories;
            _lookup = null;
        }
#endif
    }
}

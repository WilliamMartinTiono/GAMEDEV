using System.Collections.Generic;
using System.Text;
using Lexoria.Managers;
using Lexoria.Puzzle;
using Lexoria.Save;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// The Dictionary: every word the player has spelled that has a meaning,
    /// grouped by category with its Indonesian meaning, plus the achievements.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DictionaryScreen : MonoBehaviour
    {
        public const int EntriesPerPage = 13;

        [SerializeField] private Text _countLabel;
        [SerializeField] private Text _wordsLabel;
        [SerializeField] private Text _pageLabel;
        [SerializeField] private Button _prevButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Text _achievementsTitle;
        [SerializeField] private Text _achievementsLabel;
        [SerializeField] private Button _backButton;

        private readonly List<string> _lines = new List<string>();
        private int _page;

        private void Start()
        {
            _backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene(SceneNames.MainMenu));
            _prevButton.onClick.AddListener(() => ShowPage(_page - 1));
            _nextButton.onClick.AddListener(() => ShowPage(_page + 1));
            Loc.LanguageChanged += Rebuild;
            Rebuild();
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic(MusicId.Menu);
            }
        }

        private void OnDestroy()
        {
            Loc.LanguageChanged -= Rebuild;
        }

        private int PageCount => Mathf.Max(1, (_lines.Count + EntriesPerPage - 1) / EntriesPerPage);

        private void Rebuild()
        {
            SaveData data = SaveManager.Instance.Data;
            WordDatabase words = ResourceManager.Instance.Words;
            _lines.Clear();

            // Group by category (named categories first, "other words" last), then alphabetically.
            var groups = new SortedDictionary<int, List<string>>();
            foreach (string word in data.LearnedWords)
            {
                WordCategory category = words != null ? words.GetCategory(word) : WordCategory.None;
                int order = category == WordCategory.None ? 99 : (int)category;
                if (!groups.TryGetValue(order, out List<string> list))
                {
                    list = new List<string>();
                    groups[order] = list;
                }

                list.Add(word);
            }

            foreach (KeyValuePair<int, List<string>> group in groups)
            {
                group.Value.Sort(System.StringComparer.Ordinal);
                string heading = group.Key == 99 ? Loc.Get("dictionary.other") : Loc.Get("category." + group.Key);
                _lines.Add("<color=#E9B949><b>" + heading.ToUpperInvariant() + "</b></color>");
                foreach (string word in group.Value)
                {
                    Glossary.TryGetMeaning(word, out string meaning);
                    _lines.Add("<b>" + word.ToUpperInvariant() + "</b>  —  " + meaning);
                }
            }

            if (_countLabel != null)
            {
                _countLabel.text = Loc.Format("dictionary.count", data.LearnedWords.Count, Glossary.Count);
            }

            RefreshAchievements(data);
            ShowPage(Mathf.Clamp(_page, 0, PageCount - 1));
        }

        private void ShowPage(int page)
        {
            _page = Mathf.Clamp(page, 0, PageCount - 1);
            if (_lines.Count == 0)
            {
                _wordsLabel.text = Loc.Get("dictionary.empty");
            }
            else
            {
                var sb = new StringBuilder();
                int start = _page * EntriesPerPage;
                for (int i = start; i < _lines.Count && i < start + EntriesPerPage; i++)
                {
                    sb.AppendLine(_lines[i]);
                }

                _wordsLabel.text = sb.ToString();
            }

            if (_pageLabel != null)
            {
                _pageLabel.text = Loc.Format("dictionary.page", _page + 1, PageCount);
            }

            _prevButton.interactable = _page > 0;
            _nextButton.interactable = _page < PageCount - 1;
        }

        private void RefreshAchievements(SaveData data)
        {
            if (_achievementsTitle != null)
            {
                _achievementsTitle.text = Loc.Format("dictionary.achievements", data.Achievements.Count, Achievements.All.Length);
            }

            if (_achievementsLabel == null)
            {
                return;
            }

            var sb = new StringBuilder();
            foreach (string id in Achievements.All)
            {
                bool done = data.Achievements.Contains(id);
                sb.Append(done ? "<color=#E9B949>★ " : "<color=#8A8296>☆ ");
                sb.Append("<b>").Append(Loc.Get("ach." + id)).Append("</b></color>");
                sb.Append("<color=#C9C0AE> — ").Append(Loc.Get("ach." + id + ".desc")).AppendLine("</color>");
            }

            _achievementsLabel.text = sb.ToString();
        }
    }
}

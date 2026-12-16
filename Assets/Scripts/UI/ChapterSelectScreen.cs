using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Lists the five chapters; locked ones cannot be opened.</summary>
    [DisallowMultipleComponent]
    public sealed class ChapterSelectScreen : MonoBehaviour
    {
        [SerializeField] private ChapterCard[] _cards = new ChapterCard[5];
        [SerializeField] private Button _backButton;
        [SerializeField] private Text _pagesLabel;

        private void Start()
        {
            _backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene(SceneNames.MainMenu));
            Loc.LanguageChanged += Refresh;
            Refresh();
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic(MusicId.Menu);
            }

            for (int i = 0; i < _cards.Length; i++)
            {
                if (_cards[i] != null && AnimationManager.Exists)
                {
                    StartCoroutine(AnimationManager.Instance.SlideIn((RectTransform)_cards[i].transform, new Vector2(0f, -400f - 80f * i), 0.5f + 0.06f * i));
                }
            }
        }

        private void OnDestroy()
        {
            Loc.LanguageChanged -= Refresh;
        }

        private void Refresh()
        {
            ResourceManager resources = ResourceManager.Instance;
            SaveManager save = SaveManager.Instance;
            int pages = 0;
            for (int i = 0; i < _cards.Length; i++)
            {
                ChapterCard card = _cards[i];
                if (card == null)
                {
                    continue;
                }

                ChapterData chapter = resources.GetChapter(i);
                card.gameObject.SetActive(chapter != null);
                if (chapter == null)
                {
                    continue;
                }

                if (save.IsChapterCleared(chapter.Number))
                {
                    pages++;
                }

                int index = i;
                card.Bind(chapter, save.IsChapterUnlocked(chapter.Number), save.IsChapterCleared(chapter.Number), () => GameManager.Instance.StartChapter(index));
            }

            if (_pagesLabel != null)
            {
                // Each boss returns one page of the Book of Words.
                _pagesLabel.text = Loc.Format("chapters.pages", pages, _cards.Length);
            }
        }
    }
}

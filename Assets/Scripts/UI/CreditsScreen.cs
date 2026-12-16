using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Save;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// Ending and credits: the five Book pages won from the bosses (dark until
    /// their chapter is cleared), "Book complete" once all are back, and the team.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CreditsScreen : MonoBehaviour
    {
        [SerializeField] private Text _titleLabel;
        [SerializeField] private Text _subtitleLabel;
        [SerializeField] private Image[] _pageImages = new Image[5];
        [SerializeField] private Text[] _pageLabels = new Text[5];
        [SerializeField] private Text _teamLabel;
        [SerializeField] private RectTransform _scroll;
        [SerializeField] private Button _backButton;

        private static readonly Color Hidden = new Color(0.05f, 0.04f, 0.08f, 0.85f);

        private void Start()
        {
            _backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene(SceneNames.MainMenu));
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic(MusicId.Ending);
            }

            Refresh();
            if (_scroll != null && AnimationManager.Exists)
            {
                StartCoroutine(AnimationManager.Instance.SlideIn(_scroll, new Vector2(0f, -260f), 0.9f));
            }
        }

        private void Refresh()
        {
            SaveData data = SaveManager.Instance.Data;
            ResourceManager resources = ResourceManager.Instance;
            int pages = 0;
            for (int i = 0; i < _pageImages.Length; i++)
            {
                ChapterData chapter = resources.GetChapter(i);
                bool cleared = chapter != null && SaveManager.Instance.IsChapterCleared(chapter.Number);
                if (cleared)
                {
                    pages++;
                }

                Image image = _pageImages[i];
                if (image != null)
                {
                    EnemyData boss = chapter != null ? chapter.Boss : null;
                    image.sprite = boss != null ? boss.Sprite : null;
                    image.enabled = image.sprite != null;
                    image.color = cleared ? Color.white : Hidden;
                }

                if (i < _pageLabels.Length && _pageLabels[i] != null)
                {
                    _pageLabels[i].text = cleared && chapter != null ? Loc.Format("credits.page", i + 1, Loc.Get(chapter.TitleKey)) : Loc.Format("credits.page.locked", i + 1);
                }
            }

            bool complete = data.GameCompleted || pages >= _pageImages.Length;
            _titleLabel.text = Loc.Get(complete ? "credits.complete" : "credits.title");
            _subtitleLabel.text = complete ? Loc.Format("credits.complete.body", Progression.Level(data.Exp), data.LearnedWords.Count) : Loc.Format("credits.pages", pages, _pageImages.Length);
            if (_teamLabel != null)
            {
                _teamLabel.text = Loc.Get("credits.team") + "\n\nHendro\nChang Shau Liong\nWilsen Christopher Andreas\nWilliam Martin Tiono\nFarrel Wijaya\n\n" + Loc.Get("credits.thanks");
            }
        }
    }
}

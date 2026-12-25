using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Save;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Title screen: Continue (saved run), Play, Dictionary, How to Play, Settings, Credits, Quit.</summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuScreen : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Text _continueLabel;
        [SerializeField] private Button _dictionaryButton;
        [SerializeField] private Button _creditsButton;
        [SerializeField] private Button _howToButton;
        [SerializeField] private TutorialGuide _guide;
        [SerializeField] private Text _levelLabel;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private RectTransform _heroBody;
        [SerializeField] private RectTransform _titleBlock;
        [SerializeField] private Text _versionLabel;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            _playButton.onClick.AddListener(game.Play);
            if (_continueButton != null)
            {
                bool hasRun = game.HasSavedRun;
                _continueButton.gameObject.SetActive(hasRun);
                _continueButton.onClick.AddListener(game.ContinueRun);
                if (hasRun && _continueLabel != null)
                {
                    SaveData data = SaveManager.Instance.Data;
                    _continueLabel.text = Loc.Format("menu.continue", data.RunChapter + 1, data.RunBattle + 1);
                }
            }

            if (_dictionaryButton != null)
            {
                _dictionaryButton.onClick.AddListener(game.OpenDictionary);
            }

            if (_howToButton != null && _guide != null)
            {
                _howToButton.onClick.AddListener(_guide.Open);
            }

            if (_creditsButton != null)
            {
                _creditsButton.onClick.AddListener(game.OpenCredits);
            }

            if (_levelLabel != null && SaveManager.Exists)
            {
                SaveData data = SaveManager.Instance.Data;
                _levelLabel.text = Loc.Format("menu.level", Progression.Level(data.Exp), game.HeroMaxHp, data.LearnedWords.Count)
                    + (data.GameCompleted ? "  \u2022  " + Loc.Get("menu.legendary") : string.Empty);
            }

            _settingsButton.onClick.AddListener(() => GameManager.Instance.OpenSettings());
            _quitButton.onClick.AddListener(() => UIManager.Instance.Confirm(Loc.Get("menu.quit.confirm"), () => GameManager.Instance.QuitGame()));

            if (_versionLabel != null)
            {
                _versionLabel.text = "v" + Application.version;
            }

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic(MusicId.Menu);
            }

            if (AnimationManager.Exists)
            {
                AnimationManager.Instance.StartIdle(_heroBody, 10f, 3f);
                if (_titleBlock != null)
                {
                    StartCoroutine(AnimationManager.Instance.SlideIn(_titleBlock, new Vector2(0f, 300f), 0.6f));
                }
            }
        }
    }
}

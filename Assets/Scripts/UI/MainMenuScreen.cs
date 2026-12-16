using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Title screen: Play (chapter select), Settings, Quit.</summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuScreen : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private RectTransform _heroBody;
        [SerializeField] private RectTransform _titleBlock;
        [SerializeField] private Text _versionLabel;

        private void Start()
        {
            _playButton.onClick.AddListener(() => SceneManager.Instance.LoadScene(SceneNames.ChapterSelect));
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

using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Shown after a lost battle: retry with full HP, chapter select or main menu.</summary>
    [DisallowMultipleComponent]
    public sealed class GameOverScreen : MonoBehaviour
    {
        [SerializeField] private Text _statsLabel;
        [SerializeField] private Image _heroImage;
        [SerializeField] private Image _enemyImage;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _chaptersButton;
        [SerializeField] private Button _menuButton;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            BattleSession session = game.EnsureSession();
            BattleData battle = game.CurrentBattle;
            _statsLabel.text = StatsFormatter.Format(session.LastStats ?? new BattleStats());
            _heroImage.sprite = ResourceManager.Instance.Hero.Sprite;
            _heroImage.preserveAspect = true;
            _heroImage.color = new Color(0.55f, 0.5f, 0.6f, 1f);
            if (battle != null && battle.Enemy != null)
            {
                _enemyImage.sprite = battle.Enemy.Sprite;
                _enemyImage.preserveAspect = true;
            }

            _retryButton.onClick.AddListener(() => game.RetryBattle());
            _chaptersButton.onClick.AddListener(() => game.GoToChapterSelect());
            _menuButton.onClick.AddListener(() => game.GoToMainMenu());

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic(MusicId.None);
            }

            if (AnimationManager.Exists)
            {
                AnimationManager.Instance.StartIdle(_enemyImage.rectTransform, 6f, 3f);
            }
        }
    }
}

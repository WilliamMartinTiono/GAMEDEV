using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Shown after a lost battle: a tip, then retry (HP the battle began with, at least half), chapter select or main menu.</summary>
    [DisallowMultipleComponent]
    public sealed class GameOverScreen : MonoBehaviour
    {
        [SerializeField] private Text _statsLabel;
        [SerializeField] private Image _heroImage;
        [SerializeField] private Image _enemyImage;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _chaptersButton;
        [SerializeField] private Button _menuButton;
        [SerializeField] private Text _tipLabel;

        public const int TipCount = 8;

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

            if (_tipLabel != null)
            {
                _tipLabel.text = Loc.Format("gameover.tip", Loc.Get("tip." + Random.Range(1, TipCount + 1)));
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

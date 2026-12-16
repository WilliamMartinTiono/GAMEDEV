using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Shown after a won battle: stats, heal, next battle or chapter complete.</summary>
    [DisallowMultipleComponent]
    public sealed class VictoryScreen : MonoBehaviour
    {
        [SerializeField] private Text _titleLabel;
        [SerializeField] private Text _subtitleLabel;
        [SerializeField] private Text _statsLabel;
        [SerializeField] private Text _rewardLabel;
        [SerializeField] private Image _heroImage;
        [SerializeField] private Image _enemyImage;
        [SerializeField] private Image _background;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Text _continueLabel;
        [SerializeField] private Button _menuButton;
        [SerializeField] private RectTransform _panel;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            BattleSession session = game.EnsureSession();
            BattleStats stats = session.LastStats ?? new BattleStats();
            ChapterData chapter = game.CurrentChapter;
            BattleData battle = game.CurrentBattle;

            _heroImage.sprite = ResourceManager.Instance.Hero.Sprite;
            _heroImage.preserveAspect = true;
            if (battle != null && battle.Enemy != null)
            {
                _enemyImage.sprite = battle.Enemy.Sprite;
                _enemyImage.preserveAspect = true;
                _enemyImage.color = new Color(0.25f, 0.2f, 0.3f, 0.55f);
            }

            if (_background != null && chapter != null)
            {
                _background.sprite = chapter.Background;
            }

            bool allClear = session.ChapterCompleted && chapter != null && chapter.Number >= ResourceManager.Instance.ChapterCount;
            _titleLabel.text = session.ChapterCompleted ? Loc.Get("victory.chapter") : Loc.Get("victory.title");
            _subtitleLabel.text = Loc.Format("victory.defeated", stats.EnemyName);
            _statsLabel.text = StatsFormatter.Format(stats);

            string reward;
            if (allClear)
            {
                reward = Loc.Get("victory.allclear");
            }
            else if (session.ChapterCompleted)
            {
                reward = chapter != null ? Loc.Format("victory.page", chapter.Number) : string.Empty;
                if (session.UnlockedNewChapter && chapter != null)
                {
                    reward += "\n" + Loc.Format("victory.unlocked", chapter.Number + 1);
                }
            }
            else
            {
                reward = Loc.Format("victory.heal", session.LastHealAmount);
            }

            int exp = SaveManager.Instance.Data.Exp;
            string expLine = Loc.Format("victory.exp", session.LastExp, Progression.Level(exp));
            if (session.LeveledUp)
            {
                expLine += "  " + Loc.Format("victory.levelup", game.HeroMaxHp);
            }

            _rewardLabel.text = string.IsNullOrEmpty(reward) ? expLine : reward + "\n" + expLine;

            _continueLabel.text = allClear ? Loc.Get("victory.epilogue") : session.ChapterCompleted ? Loc.Get("victory.chapters") : Loc.Get("victory.next");
            _continueButton.onClick.AddListener(() => game.ContinueAfterVictory());
            _menuButton.onClick.AddListener(() => game.GoToMainMenu());

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(session.LeveledUp ? SfxId.Achievement : SfxId.Victory);
                AudioManager.Instance.PlayMusic(MusicId.Menu);
            }

            if (AnimationManager.Exists)
            {
                AnimationManager.Instance.StartIdle(_heroImage.rectTransform, 8f, 2.2f);
                if (_panel != null)
                {
                    StartCoroutine(AnimationManager.Instance.Pop(_panel, 1.05f, 0.45f));
                }
            }
        }
    }
}

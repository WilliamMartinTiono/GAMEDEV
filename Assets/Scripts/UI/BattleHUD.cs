using System.Collections;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Battle text elements: stage, turn, Ink Streak, intent, statuses and banners.</summary>
    [DisallowMultipleComponent]
    public sealed class BattleHUD : MonoBehaviour
    {
        [SerializeField] private Text _stageLabel;
        [SerializeField] private Text _turnLabel;
        [SerializeField] private Text _comboLabel;
        [SerializeField] private Text _intentLabel;
        [SerializeField] private Image _intentPanel;
        [SerializeField] private Text _heroStatusLabel;
        [SerializeField] private Text _enemyStatusLabel;
        [SerializeField] private Text _guardianLabel;
        [SerializeField] private Text _messageLabel;
        [SerializeField] private CanvasGroup _bannerGroup;
        [SerializeField] private Text _bannerLabel;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private Text _bossTag;
        [SerializeField] private GameObject _timerRoot;
        [SerializeField] private Image _timerFill;
        [SerializeField] private Text _timerLabel;

        private Coroutine _bannerRoutine;
        private Coroutine _messageRoutine;

        public Button PauseButton => _pauseButton;

        private void Awake()
        {
            if (_bannerGroup != null)
            {
                _bannerGroup.alpha = 0f;
            }

            if (_messageLabel != null)
            {
                _messageLabel.text = string.Empty;
            }

            SetCombo(0);
        }

        public void SetStage(int chapter, int battle, int battleCount, bool boss)
        {
            if (_stageLabel != null)
            {
                _stageLabel.text = Loc.Format("battle.stage", chapter, battle, battleCount);
            }

            if (_bossTag != null)
            {
                _bossTag.gameObject.SetActive(boss);
                _bossTag.text = Loc.Get("battle.boss");
            }
        }

        private static readonly Color TimerCalm = new Color(0.55f, 0.92f, 0.85f, 1f);
        private static readonly Color TimerWarn = new Color(0.96f, 0.80f, 0.35f, 1f);
        private static readonly Color TimerDanger = new Color(0.90f, 0.25f, 0.20f, 1f);

        /// <summary>Turn countdown: bar plus whole seconds, turning yellow then red.</summary>
        public void SetTimer(float remaining, float total)
        {
            if (_timerRoot != null && !_timerRoot.activeSelf)
            {
                _timerRoot.SetActive(true);
            }

            // Touch the UI only when something visible changes, so the canvas is not rebuilt every frame.
            float ratio = total > 0f ? Mathf.Round(Mathf.Clamp01(remaining / total) * 200f) / 200f : 0f;
            int seconds = Mathf.CeilToInt(Mathf.Max(0f, remaining));
            Color color = remaining <= 5f ? TimerDanger : remaining <= 10f ? TimerWarn : TimerCalm;
            if (_timerFill != null && !Mathf.Approximately(_timerFill.fillAmount, ratio))
            {
                _timerFill.fillAmount = ratio;
                _timerFill.color = color;
            }

            if (_timerLabel != null && seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _timerLabel.text = seconds.ToString();
                _timerLabel.color = color;
            }
        }

        private int _shownSeconds = -1;

        public void HideTimer()
        {
            _shownSeconds = -1;
            if (_timerRoot != null && _timerRoot.activeSelf)
            {
                _timerRoot.SetActive(false);
            }
        }

        public void SetTurn(int turn)
        {
            if (_turnLabel != null)
            {
                _turnLabel.text = Loc.Format("battle.turn", turn);
            }
        }

        public void SetCombo(int streak)
        {
            if (_comboLabel == null)
            {
                return;
            }

            bool show = streak >= 2;
            _comboLabel.gameObject.SetActive(show);
            if (show)
            {
                _comboLabel.text = Loc.Format("battle.combo", streak);
                StartCoroutine(Tweens.Scale(_comboLabel.transform, Vector3.one * 1.25f, 0.01f, Ease.Linear));
                StartCoroutine(Tweens.Scale(_comboLabel.transform, Vector3.one, 0.3f, Ease.OutBack));
            }
        }

        public void SetIntent(string text, bool dangerous)
        {
            if (_intentLabel != null)
            {
                _intentLabel.text = text;
            }

            if (_intentPanel != null)
            {
                _intentPanel.color = dangerous ? new Color(0.55f, 0.12f, 0.10f, 0.9f) : new Color(0.10f, 0.08f, 0.14f, 0.82f);
            }
        }

        public void SetStatuses(string hero, string enemy)
        {
            if (_heroStatusLabel != null)
            {
                _heroStatusLabel.text = hero;
            }

            if (_enemyStatusLabel != null)
            {
                _enemyStatusLabel.text = enemy;
            }
        }

        public void SetGuardian(string companionName)
        {
            if (_guardianLabel != null)
            {
                _guardianLabel.text = Loc.Format("battle.guardian", companionName);
            }
        }

        public void ShowBanner(string text)
        {
            if (_bannerGroup == null || _bannerLabel == null)
            {
                return;
            }

            if (_bannerRoutine != null)
            {
                StopCoroutine(_bannerRoutine);
            }

            _bannerRoutine = StartCoroutine(BannerRoutine(text));
        }

        private IEnumerator BannerRoutine(string text)
        {
            _bannerLabel.text = text;
            yield return Tweens.Fade(_bannerGroup, 1f, 0.15f, false);
            yield return new WaitForSeconds(0.7f);
            yield return Tweens.Fade(_bannerGroup, 0f, 0.25f, false);
            _bannerRoutine = null;
        }

        public void ShowMessage(string text, float seconds = 2.2f)
        {
            if (_messageLabel == null)
            {
                return;
            }

            if (_messageRoutine != null)
            {
                StopCoroutine(_messageRoutine);
            }

            _messageRoutine = StartCoroutine(MessageRoutine(text, seconds));
        }

        private IEnumerator MessageRoutine(string text, float seconds)
        {
            _messageLabel.text = text;
            yield return new WaitForSeconds(seconds);
            _messageLabel.text = string.Empty;
            _messageRoutine = null;
        }
    }
}

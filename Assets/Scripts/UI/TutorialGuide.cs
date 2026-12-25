using System;
using System.Collections;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>One page of the guide: the text keys "guide.{Key}.title" / ".body" and the element to highlight.</summary>
    [Serializable]
    public sealed class GuideStep
    {
        public string Key;
        public RectTransform Target;
        public float Padding = 14f;
    }

    /// <summary>
    /// How to Play: dims the screen, cuts a spotlight around one element at a time
    /// (the board, the Attack button, the enemy intent...) and explains what it does.
    /// Next / Back / Skip with the mouse, or Enter / Space, Backspace and Esc on the keyboard.
    /// Steps without a target show the text in the middle of the screen.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TutorialGuide : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _root;
        [SerializeField] private RectTransform _dimTop;
        [SerializeField] private RectTransform _dimBottom;
        [SerializeField] private RectTransform _dimLeft;
        [SerializeField] private RectTransform _dimRight;
        [SerializeField] private RectTransform _highlight;
        [SerializeField] private Image _highlightImage;
        [SerializeField] private RectTransform _callout;
        [SerializeField] private Text _stepLabel;
        [SerializeField] private Text _titleLabel;
        [SerializeField] private Text _bodyLabel;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Text _nextLabel;
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _skipButton;
        [SerializeField] private Button _dontShowButton;
        [SerializeField] private Text _dontShowLabel;
        [SerializeField] private GuideStep[] _steps = new GuideStep[0];

        private const float CalloutGap = 26f;
        private int _index;
        private bool _dontShowAgain;

        public bool IsOpen { get; private set; }

        /// <summary>Raised when the guide opens (true) and closes (false).</summary>
        public event Action<bool> OpenChanged;

        private void Awake()
        {
            _nextButton.onClick.AddListener(Next);
            _backButton.onClick.AddListener(Back);
            _skipButton.onClick.AddListener(Finish);
            if (_dontShowButton != null)
            {
                _dontShowButton.onClick.AddListener(ToggleDontShow);
            }

            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            gameObject.SetActive(false);
        }

        /// <summary>Shows every step and waits until the player finishes or skips.</summary>
        public IEnumerator Run()
        {
            if (_steps == null || _steps.Length == 0)
            {
                yield break;
            }

            Open();
            while (IsOpen)
            {
                yield return null;
            }
        }

        public void Open()
        {
            if (IsOpen || _steps == null || _steps.Length == 0)
            {
                return;
            }

            IsOpen = true;
            _index = 0;
            _dontShowAgain = SaveManager.Exists && !SaveManager.Instance.Data.Settings.ShowGuide;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _group.blocksRaycasts = true;
            _group.interactable = true;
            StartCoroutine(Tweens.Fade(_group, 1f, 0.2f));
            Loc.LanguageChanged += ShowCurrent;
            ShowCurrent();
            OpenChanged?.Invoke(true);
        }

        private void Next()
        {
            Click();
            if (_index >= _steps.Length - 1)
            {
                Finish();
                return;
            }

            _index++;
            ShowCurrent();
        }

        private void Back()
        {
            if (_index == 0)
            {
                return;
            }

            Click();
            _index--;
            ShowCurrent();
        }

        private void ToggleDontShow()
        {
            Click();
            _dontShowAgain = !_dontShowAgain;
            RefreshDontShow();
        }

        private void Finish()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            Loc.LanguageChanged -= ShowCurrent;
            if (SaveManager.Exists)
            {
                SaveManager.Instance.Data.Settings.ShowGuide = !_dontShowAgain;
                SaveManager.Instance.Data.TutorialDone = true;
                SaveManager.Instance.Save();
            }

            _group.blocksRaycasts = false;
            _group.interactable = false;
            StartCoroutine(CloseRoutine());
            OpenChanged?.Invoke(false);
        }

        private IEnumerator CloseRoutine()
        {
            yield return Tweens.Fade(_group, 0f, 0.15f);
            if (!IsOpen)
            {
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsOpen)
            {
                return;
            }

            // Keep the spotlight on its target (HUD elements can move while sliding in).
            Place(_steps[_index]);
            if (_highlightImage != null)
            {
                Color color = _highlightImage.color;
                color.a = 0.55f + 0.45f * Mathf.PingPong(Time.unscaledTime * 1.6f, 1f);
                _highlightImage.color = color;
            }

            InputManager input = InputManager.Instance;
            if (input == null)
            {
                return;
            }

            if (input.AdvancePressed || ReadEnter())
            {
                Next();
            }
            else if (input.PausePressed)
            {
                Finish();
            }
        }

        private static bool ReadEnter()
        {
#if ENABLE_INPUT_SYSTEM && LEXORIA_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            return keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.RightArrow);
#endif
        }

        private void ShowCurrent()
        {
            GuideStep step = _steps[_index];
            _stepLabel.text = Loc.Format("guide.step", _index + 1, _steps.Length);
            _titleLabel.text = Loc.Get("guide." + step.Key + ".title");
            _bodyLabel.text = Loc.Get("guide." + step.Key + ".body");
            _backButton.interactable = _index > 0;
            _nextLabel.text = Loc.Get(_index >= _steps.Length - 1 ? "guide.done" : "guide.next");
            RefreshDontShow();
            Place(step);
            _callout.localScale = Vector3.one * 0.94f;
            StartCoroutine(Tweens.Scale(_callout, Vector3.one, 0.18f, Ease.OutBack, true));
        }

        private void RefreshDontShow()
        {
            if (_dontShowLabel != null)
            {
                _dontShowLabel.text = (_dontShowAgain ? "[x] " : "[  ] ") + Loc.Get("guide.dontshow");
            }
        }

        /// <summary>Moves the spotlight hole, the four dim pieces and the callout for <paramref name="step"/>.</summary>
        private void Place(GuideStep step)
        {
            Rect area = _root.rect;
            bool hasTarget = step.Target != null && step.Target.gameObject.activeInHierarchy;
            Rect hole = hasTarget ? LocalRect(step.Target, step.Padding) : new Rect(area.center, Vector2.zero);
            hole.xMin = Mathf.Clamp(hole.xMin, area.xMin, area.xMax);
            hole.xMax = Mathf.Clamp(hole.xMax, area.xMin, area.xMax);
            hole.yMin = Mathf.Clamp(hole.yMin, area.yMin, area.yMax);
            hole.yMax = Mathf.Clamp(hole.yMax, area.yMin, area.yMax);

            SetRect(_dimTop, new Rect(area.xMin, hole.yMax, area.width, area.yMax - hole.yMax));
            SetRect(_dimBottom, new Rect(area.xMin, area.yMin, area.width, hole.yMin - area.yMin));
            SetRect(_dimLeft, new Rect(area.xMin, hole.yMin, hole.xMin - area.xMin, hole.height));
            SetRect(_dimRight, new Rect(hole.xMax, hole.yMin, area.xMax - hole.xMax, hole.height));

            _highlight.gameObject.SetActive(hasTarget);
            if (hasTarget)
            {
                SetRect(_highlight, hole);
            }

            // Callout: below the hole when the hole is in the upper half, above it otherwise; centred when there is no target.
            Vector2 size = _callout.rect.size;
            Vector2 center;
            if (!hasTarget)
            {
                center = area.center;
            }
            else
            {
                bool below = hole.center.y > area.center.y;
                float y = below ? hole.yMin - CalloutGap - size.y * 0.5f : hole.yMax + CalloutGap + size.y * 0.5f;
                // Not enough room on that side (a tall target such as the board): put it beside the hole.
                if (y - size.y * 0.5f < area.yMin || y + size.y * 0.5f > area.yMax)
                {
                    bool right = hole.center.x < area.center.x;
                    float x = right ? hole.xMax + CalloutGap + size.x * 0.5f : hole.xMin - CalloutGap - size.x * 0.5f;
                    center = new Vector2(x, hole.center.y);
                }
                else
                {
                    center = new Vector2(hole.center.x, y);
                }
            }

            center.x = Mathf.Clamp(center.x, area.xMin + size.x * 0.5f + 10f, area.xMax - size.x * 0.5f - 10f);
            center.y = Mathf.Clamp(center.y, area.yMin + size.y * 0.5f + 10f, area.yMax - size.y * 0.5f - 10f);
            _callout.anchoredPosition = center;
        }

        private Rect LocalRect(RectTransform target, float padding)
        {
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 4; i++)
            {
                Vector3 local = _root.InverseTransformPoint(corners[i]);
                min = Vector2.Min(min, local);
                max = Vector2.Max(max, local);
            }

            return Rect.MinMaxRect(min.x - padding, min.y - padding, max.x + padding, max.y + padding);
        }

        /// <summary>Places a centre-anchored rect at <paramref name="rect"/> in root-local units.</summary>
        private static void SetRect(RectTransform target, Rect rect)
        {
            target.anchoredPosition = rect.center;
            target.sizeDelta = new Vector2(Mathf.Max(0f, rect.width), Mathf.Max(0f, rect.height));
        }

        private static void Click()
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(SfxId.Click);
            }
        }
    }
}

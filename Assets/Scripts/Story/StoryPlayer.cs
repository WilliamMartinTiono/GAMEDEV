using System;
using System.Collections;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Story
{
    /// <summary>
    /// Visual-novel style dialogue over the battle: portraits on both sides,
    /// a framed text box with a typewriter effect, click / Enter / Space to
    /// continue, and a Skip button.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StoryPlayer : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _leftPortrait;
        [SerializeField] private Image _rightPortrait;
        [SerializeField] private Text _nameLabel;
        [SerializeField] private GameObject _namePlate;
        [SerializeField] private Text _bodyLabel;
        [SerializeField] private Text _continueHint;
        [SerializeField] private Button _skipButton;

        [Min(5f)]
        [SerializeField] private float _charactersPerSecond = 55f;

        private static readonly Color Speaking = Color.white;
        private static readonly Color Listening = new Color(0.45f, 0.45f, 0.55f, 1f);

        private bool _skip;
        private bool _advance;

        public bool IsPlaying { get; private set; }

        private int _baseFontSize;

        private void Awake()
        {
            _baseFontSize = _bodyLabel != null ? _bodyLabel.fontSize : 0;
            if (_skipButton != null)
            {
                _skipButton.onClick.AddListener(() => _skip = true);
            }

            Hide();
        }

        /// <summary>Plays a scene from <see cref="StoryScript"/>. Portraits come from <paramref name="portraitFor"/>.</summary>
        public IEnumerator Play(string key, Func<string, Sprite> portraitFor)
        {
            if (!StoryScript.TryGet(key, out StoryLine[] lines) || lines.Length == 0)
            {
                yield break;
            }

            IsPlaying = true;
            _skip = false;
            ApplySettings();
            SetPortrait(_leftPortrait, null);
            SetPortrait(_rightPortrait, null);
            yield return Fade(1f, 0.25f);

            foreach (StoryLine line in lines)
            {
                if (_skip)
                {
                    break;
                }

                ShowSpeaker(line, portraitFor);
                yield return TypeLine(line.Text);
                if (_skip)
                {
                    break;
                }

                if (_continueHint != null)
                {
                    _continueHint.gameObject.SetActive(true);
                }

                yield return WaitForAdvance();
            }

            yield return Fade(0f, 0.2f);
            Hide();
            IsPlaying = false;
        }

        /// <summary>Text size and typewriter speed from Settings (accessibility).</summary>
        private void ApplySettings()
        {
            if (!SaveManager.Exists)
            {
                return;
            }

            Save.SettingsData settings = SaveManager.Instance.Data.Settings;
            _charactersPerSecond = settings.CharactersPerSecond;
            if (_bodyLabel != null && _baseFontSize > 0)
            {
                _bodyLabel.fontSize = Mathf.RoundToInt(_baseFontSize * settings.TextScale);
            }
        }

        private void ShowSpeaker(StoryLine line, Func<string, Sprite> portraitFor)
        {
            if (_namePlate != null)
            {
                _namePlate.SetActive(!line.IsNarration);
            }

            if (_nameLabel != null)
            {
                _nameLabel.text = line.IsNarration ? string.Empty : line.Speaker;
            }

            if (line.IsNarration)
            {
                Dim(_leftPortrait);
                Dim(_rightPortrait);
                return;
            }

            Sprite portrait = portraitFor != null ? portraitFor(line.Speaker) : null;
            Image speaking = line.Side == StorySide.Left ? _leftPortrait : _rightPortrait;
            Image other = line.Side == StorySide.Left ? _rightPortrait : _leftPortrait;
            bool changed = speaking != null && speaking.sprite != portrait;
            SetPortrait(speaking, portrait);
            if (speaking != null)
            {
                speaking.color = Speaking;
                if (changed && AnimationManager.Exists)
                {
                    StartCoroutine(AnimationManager.Instance.SlideIn(speaking.rectTransform, new Vector2(line.Side == StorySide.Left ? -160f : 160f, 0f), 0.3f));
                }
                else if (AnimationManager.Exists)
                {
                    StartCoroutine(AnimationManager.Instance.Pop(speaking.transform, 1.04f, 0.2f));
                }
            }

            Dim(other);
        }

        private static void SetPortrait(Image image, Sprite sprite)
        {
            if (image == null)
            {
                return;
            }

            image.sprite = sprite;
            image.enabled = sprite != null;
            image.preserveAspect = true;
        }

        private static void Dim(Image image)
        {
            if (image != null && image.enabled)
            {
                image.color = Listening;
            }
        }

        private IEnumerator TypeLine(string text)
        {
            if (_continueHint != null)
            {
                _continueHint.gameObject.SetActive(false);
            }

            _advance = false;
            float shown = 0f;
            int last = -1;
            while (shown < text.Length && !_skip && _charactersPerSecond > 0f)
            {
                if (_advance)
                {
                    break;
                }

                shown += _charactersPerSecond * Time.unscaledDeltaTime;
                int count = Mathf.Min(text.Length, Mathf.FloorToInt(shown));
                if (count != last)
                {
                    last = count;
                    _bodyLabel.text = text.Substring(0, count);
                    if (count % 3 == 0 && AudioManager.Exists)
                    {
                        AudioManager.Instance.PlaySfx(SfxId.Typewriter, UnityEngine.Random.Range(0.9f, 1.1f));
                    }
                }

                yield return null;
                PollInput();
            }

            _bodyLabel.text = text;
            _advance = false;
        }

        private IEnumerator WaitForAdvance()
        {
            _advance = false;
            while (!_advance && !_skip)
            {
                yield return null;
                PollInput();
            }

            _advance = false;
        }

        private void PollInput()
        {
            InputManager input = InputManager.Instance;
            if (input == null)
            {
                return;
            }

            // Pointer anywhere (the Skip button sets its own flag) or Enter advances.
            if (input.SubmitPressed || input.AdvancePressed || (input.PointerDown && !OverSkipButton(input.PointerPosition)))
            {
                _advance = true;
            }
        }

        private bool OverSkipButton(Vector2 screenPoint)
        {
            if (_skipButton == null)
            {
                return false;
            }

            var canvas = GetComponentInParent<Canvas>();
            Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            return RectTransformUtility.RectangleContainsScreenPoint((RectTransform)_skipButton.transform, screenPoint, camera);
        }

        private IEnumerator Fade(float to, float duration)
        {
            if (_group == null)
            {
                yield break;
            }

            _group.blocksRaycasts = true;
            _group.interactable = true;
            yield return Tweens.Fade(_group, to, duration);
        }

        private void Hide()
        {
            if (_group != null)
            {
                _group.alpha = 0f;
                _group.blocksRaycasts = false;
                _group.interactable = false;
            }
        }
    }
}

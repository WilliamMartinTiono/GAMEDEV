using System.Collections;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// HP display built on the Heart Bar art. Hearts mode (hero): five hearts,
    /// each worth a fifth of max HP, full or half or empty. Fill mode (enemies):
    /// a fill inside the same frame with a trailing "lost HP" bar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HPBar : MonoBehaviour
    {
        public enum DisplayMode
        {
            Hearts = 0,
            Fill = 1
        }

        [SerializeField] private DisplayMode _mode = DisplayMode.Hearts;
        [SerializeField] private Image[] _hearts = new Image[5];
        [SerializeField] private Sprite _heartFull;
        [SerializeField] private Sprite _heartHalf;
        [SerializeField] private Sprite _heartEmpty;
        [SerializeField] private Image _fill;
        [SerializeField] private Image _trail;
        [SerializeField] private Image _fillBack;
        [SerializeField] private Text _valueLabel;
        [SerializeField] private Text _nameLabel;

        private Coroutine _trailRoutine;
        private int _lastHp = -1;

        public DisplayMode Mode
        {
            get => _mode;
            set
            {
                _mode = value;
                ApplyMode();
            }
        }

        private void Awake()
        {
            ApplyMode();
        }

        private void ApplyMode()
        {
            bool hearts = _mode == DisplayMode.Hearts;
            foreach (Image heart in _hearts)
            {
                if (heart != null)
                {
                    heart.gameObject.SetActive(hearts);
                }
            }

            if (_fill != null)
            {
                _fill.gameObject.SetActive(!hearts);
            }

            if (_trail != null)
            {
                _trail.gameObject.SetActive(!hearts);
            }

            if (_fillBack != null)
            {
                _fillBack.gameObject.SetActive(!hearts);
            }
        }

        public void SetName(string displayName)
        {
            if (_nameLabel != null)
            {
                _nameLabel.text = displayName;
            }
        }

        public void Set(int hp, int maxHp, bool animate = true)
        {
            maxHp = Mathf.Max(1, maxHp);
            hp = Mathf.Clamp(hp, 0, maxHp);
            if (_valueLabel != null)
            {
                _valueLabel.text = hp + " / " + maxHp;
            }

            float ratio = hp / (float)maxHp;
            if (_mode == DisplayMode.Hearts)
            {
                SetHearts(hp, maxHp);
            }
            else if (_fill != null)
            {
                _fill.fillAmount = ratio;
                if (_trail != null)
                {
                    if (!animate || !isActiveAndEnabled || ratio > _trail.fillAmount)
                    {
                        _trail.fillAmount = ratio;
                    }
                    else
                    {
                        if (_trailRoutine != null)
                        {
                            StopCoroutine(_trailRoutine);
                        }

                        _trailRoutine = StartCoroutine(TrailRoutine(ratio));
                    }
                }
            }

            if (animate && _lastHp >= 0 && hp != _lastHp && isActiveAndEnabled)
            {
                StartCoroutine(Tweens.Scale(transform, Vector3.one * 1.06f, 0.08f, Ease.OutQuad));
                StartCoroutine(SettleScale());
            }

            _lastHp = hp;
        }

        private IEnumerator SettleScale()
        {
            yield return new WaitForSeconds(0.08f);
            yield return Tweens.Scale(transform, Vector3.one, 0.15f, Ease.OutQuad);
        }

        private void SetHearts(int hp, int maxHp)
        {
            int count = _hearts.Length;
            if (count == 0)
            {
                return;
            }

            float segment = maxHp / (float)count;
            for (int i = 0; i < count; i++)
            {
                Image heart = _hearts[i];
                if (heart == null)
                {
                    continue;
                }

                float value = (hp - i * segment) / segment;
                Sprite sprite = value >= 0.75f ? _heartFull : value > 0f ? _heartHalf : _heartEmpty;
                if (sprite != null)
                {
                    heart.sprite = sprite;
                }
            }
        }

        private IEnumerator TrailRoutine(float target)
        {
            yield return new WaitForSeconds(0.35f);
            float from = _trail.fillAmount;
            yield return Tweens.Run(0.4f, Ease.OutQuad, t => _trail.fillAmount = Mathf.Lerp(from, target, t), () => _trail != null);
            _trailRoutine = null;
        }
    }
}

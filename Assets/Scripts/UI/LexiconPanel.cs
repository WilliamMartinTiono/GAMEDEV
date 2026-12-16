using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// Hero-side battle panel: the battle's secret word (letters reveal turn by turn)
    /// and the Lexicon Burst ink gauge, which glows and pulses once it is full.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LexiconPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _secretRoot;
        [SerializeField] private Text _secretLabel;
        [SerializeField] private Image _secretFrame;
        [SerializeField] private Image _inkFill;
        [SerializeField] private Text _inkLabel;
        [SerializeField] private RectTransform _inkRoot;
        [SerializeField] private Color _inkColor = new Color(0.45f, 0.55f, 1f, 1f);
        [SerializeField] private Color _readyColor = new Color(1f, 0.82f, 0.3f, 1f);
        [SerializeField] private Color _foundColor = new Color(0.5f, 1f, 0.6f, 1f);

        private float _target;
        private float _shown;
        private bool _ready;
        private float _secretPunch;

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _shown = Mathf.MoveTowards(_shown, _target, dt * 1.5f);
            if (_inkFill != null)
            {
                _inkFill.fillAmount = _shown;
                _inkFill.color = _ready ? Color.Lerp(_readyColor, Color.white, 0.35f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7f))) : _inkColor;
            }

            if (_inkRoot != null)
            {
                float pulse = _ready ? 1f + 0.04f * Mathf.Sin(Time.unscaledTime * 7f) : 1f;
                _inkRoot.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (_secretRoot != null && _secretPunch > 0f)
            {
                _secretPunch = Mathf.Max(0f, _secretPunch - dt * 3f);
                float scale = 1f + 0.18f * Mathf.Sin(_secretPunch * Mathf.PI);
                _secretRoot.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        public void SetInk(float value, bool ready)
        {
            _target = Mathf.Clamp01(value);
            _ready = ready;
            if (_inkLabel != null)
            {
                _inkLabel.text = ready ? Loc.Get("burst.ready") : Loc.Format("burst.gauge", Mathf.RoundToInt(_target * 100f));
                _inkLabel.color = ready ? _readyColor : Color.white;
            }
        }

        /// <summary>Shows the secret word line; <paramref name="text"/> is already formatted.</summary>
        public void SetSecret(string text, bool found, bool punch)
        {
            if (_secretRoot == null)
            {
                return;
            }

            _secretRoot.SetActive(!string.IsNullOrEmpty(text));
            if (_secretLabel != null)
            {
                _secretLabel.text = text;
                _secretLabel.color = found ? _foundColor : Color.white;
            }

            if (_secretFrame != null)
            {
                _secretFrame.color = found ? _foundColor : _readyColor;
            }

            if (punch)
            {
                _secretPunch = 1f;
            }
        }
    }
}

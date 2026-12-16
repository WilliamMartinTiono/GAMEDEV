using System.Collections;
using Lexoria.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Characters
{
    /// <summary>
    /// Battle presentation of the hero, a companion, an enemy or a boss.
    /// The root moves for lunges and shakes; the Body child bobs while idle,
    /// so the two motions never fight.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class CharacterView : MonoBehaviour
    {
        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _image;
        [SerializeField] private Image _shadow;
        [SerializeField] private Image _aura;
        [SerializeField] private Text _sealsLabel;

        [Tooltip("True when the art faces right (attacks toward +X).")]
        [SerializeField] private bool _facesRight = true;

        private RectTransform _rect;
        private Vector2 _homePosition;
        private Coroutine _auraRoutine;

        public RectTransform Rect => _rect != null ? _rect : (_rect = (RectTransform)transform);
        public RectTransform Body => _body;
        public Image Image => _image;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _homePosition = _rect.anchoredPosition;
        }

        public void Setup(Sprite sprite, float scale = 1f)
        {
            gameObject.SetActive(true);
            if (_image != null)
            {
                _image.sprite = sprite;
                _image.color = Color.white;
                _image.preserveAspect = true;
                _image.enabled = sprite != null;
            }

            if (_shadow != null)
            {
                _shadow.enabled = sprite != null;
            }

            Rect.localScale = Vector3.one * Mathf.Max(0.1f, scale);
            Rect.anchoredPosition = _homePosition;
            if (_sealsLabel != null)
            {
                _sealsLabel.gameObject.SetActive(false);
            }

            if (_aura != null && isActiveAndEnabled)
            {
                if (_auraRoutine != null)
                {
                    StopCoroutine(_auraRoutine);
                }

                _auraRoutine = StartCoroutine(AuraRoutine());
            }
        }

        public void StartIdle()
        {
            if (AnimationManager.Exists && _body != null)
            {
                AnimationManager.Instance.StartIdle(_body);
            }
        }

        public void StopIdle()
        {
            if (AnimationManager.Exists && _body != null)
            {
                AnimationManager.Instance.StopIdle(_body);
            }
        }

        public IEnumerator PlayAttack()
        {
            if (!AnimationManager.Exists)
            {
                yield break;
            }

            yield return AnimationManager.Instance.Lunge(Rect, _facesRight ? Vector2.right : Vector2.left);
        }

        public IEnumerator PlayHit()
        {
            if (!AnimationManager.Exists)
            {
                yield break;
            }

            AnimationManager.Instance.Run(AnimationManager.Instance.Flash(_image, new Color(1f, 0.35f, 0.35f, 1f), 0.3f));
            yield return AnimationManager.Instance.Shake(Rect, 20f, 0.3f);
        }

        public IEnumerator PlayBuff(Color color)
        {
            if (!AnimationManager.Exists)
            {
                yield break;
            }

            AnimationManager.Instance.Run(AnimationManager.Instance.Flash(_image, color, 0.45f));
            yield return AnimationManager.Instance.Pop(Rect, 1.08f, 0.35f);
        }

        public IEnumerator PlayDefeat()
        {
            StopIdle();
            if (!AnimationManager.Exists)
            {
                yield break;
            }

            yield return AnimationManager.Instance.Defeat(Rect, _image);
        }

        public void SetSeals(int remaining, int total)
        {
            if (_sealsLabel == null)
            {
                return;
            }

            _sealsLabel.gameObject.SetActive(total > 0);
            if (total <= 0)
            {
                return;
            }

            var builder = new System.Text.StringBuilder(total * 2);
            for (int i = 0; i < total; i++)
            {
                builder.Append(i < remaining ? 'O' : '.');
                if (i < total - 1)
                {
                    builder.Append(' ');
                }
            }

            _sealsLabel.text = builder.ToString();
        }

        private IEnumerator AuraRoutine()
        {
            float phase = 0f;
            Color baseColor = _aura.color;
            while (_aura != null)
            {
                phase += Time.deltaTime * 2f;
                float pulse = 0.5f + 0.5f * Mathf.Sin(phase);
                _aura.color = new Color(baseColor.r, baseColor.g, baseColor.b, Mathf.Lerp(0.25f, 0.6f, pulse));
                _aura.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.95f, 1.05f, pulse);
                yield return null;
            }
        }
    }
}

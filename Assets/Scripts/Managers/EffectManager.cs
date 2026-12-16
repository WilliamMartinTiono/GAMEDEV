using System.Collections;
using Lexoria.UI;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Managers
{
    /// <summary>Battle-scene visual effects: floating numbers, bursts, screen flash and shake.</summary>
    [DisallowMultipleComponent]
    public sealed class EffectManager : ManagerBase<EffectManager>
    {
        public static readonly Color DamageColor = new Color(1f, 0.86f, 0.35f, 1f);
        public static readonly Color CritColor = new Color(1f, 0.45f, 0.2f, 1f);
        public static readonly Color HurtColor = new Color(1f, 0.35f, 0.35f, 1f);
        public static readonly Color HealColor = new Color(0.45f, 1f, 0.55f, 1f);
        public static readonly Color InfoColor = new Color(0.75f, 0.9f, 1f, 1f);

        [SerializeField] private RectTransform _effectsRoot;
        [SerializeField] private DamageText _damageTextPrefab;
        [SerializeField] private Image _flashOverlay;
        [SerializeField] private RectTransform _shakeTarget;
        [SerializeField] private Sprite _burstSprite;

        public void SpawnText(Vector3 worldPosition, string text, Color color, float scale = 1f, Vector2 offset = default)
        {
            if (_damageTextPrefab == null || _effectsRoot == null)
            {
                return;
            }

            DamageText instance = Instantiate(_damageTextPrefab, _effectsRoot);
            var rect = (RectTransform)instance.transform;
            rect.anchoredPosition = (Vector2)_effectsRoot.InverseTransformPoint(worldPosition) + offset;
            instance.Play(text, color, scale);
        }

        public void Burst(Vector3 worldPosition, Color color, float size = 260f)
        {
            if (_effectsRoot == null)
            {
                return;
            }

            var go = new GameObject("Burst", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(_effectsRoot, false);
            var rect = (RectTransform)go.transform;
            rect.anchoredPosition = _effectsRoot.InverseTransformPoint(worldPosition);
            rect.sizeDelta = new Vector2(size, size);
            var image = go.GetComponent<Image>();
            image.sprite = _burstSprite;
            image.raycastTarget = false;
            image.color = color;
            StartCoroutine(BurstRoutine(rect, image, color));
        }

        private static IEnumerator BurstRoutine(RectTransform rect, Image image, Color color)
        {
            rect.localScale = Vector3.one * 0.2f;
            yield return Tweens.Run(0.4f, Ease.OutQuad, t =>
            {
                rect.localScale = Vector3.one * Mathf.Lerp(0.2f, 1.2f, t);
                image.color = new Color(color.r, color.g, color.b, color.a * (1f - t));
            }, () => rect != null);
            if (rect != null)
            {
                Destroy(rect.gameObject);
            }
        }

        public void Flash(Color color, float duration = 0.25f)
        {
            if (_flashOverlay != null)
            {
                StartCoroutine(FlashRoutine(color, duration));
            }
        }

        private IEnumerator FlashRoutine(Color color, float duration)
        {
            _flashOverlay.color = color;
            yield return Tweens.Color(_flashOverlay, new Color(color.r, color.g, color.b, 0f), duration);
        }

        public void Shake(float strength = 14f, float duration = 0.25f)
        {
            if (_shakeTarget != null && AnimationManager.Exists)
            {
                StartCoroutine(AnimationManager.Instance.Shake(_shakeTarget, strength, duration));
            }
        }
    }
}

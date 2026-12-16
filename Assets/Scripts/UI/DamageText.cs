using System.Collections;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Floating combat number or word that rises, pops and fades out.</summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class DamageText : MonoBehaviour
    {
        [SerializeField] private Text _label;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private float _rise = 110f;
        [SerializeField] private float _lifetime = 0.9f;

        public void Play(string text, Color color, float scale)
        {
            _label.text = text;
            _label.color = color;
            transform.localScale = Vector3.one * scale;
            StartCoroutine(PlayRoutine(scale));
        }

        private IEnumerator PlayRoutine(float scale)
        {
            var rect = (RectTransform)transform;
            Vector2 start = rect.anchoredPosition + new Vector2(Random.Range(-20f, 20f), 0f);
            Vector2 end = start + new Vector2(0f, _rise);
            rect.localScale = Vector3.one * scale * 0.4f;
            StartCoroutine(Tweens.Scale(rect, Vector3.one * scale, 0.2f, Ease.OutBack));
            yield return Tweens.Run(_lifetime, Ease.OutQuad, t =>
            {
                rect.anchoredPosition = Vector2.LerpUnclamped(start, end, t);
                if (_group != null)
                {
                    _group.alpha = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
                }
            }, () => rect != null);
            Destroy(gameObject);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Managers
{
    /// <summary>
    /// Code-driven animations shared by every scene: idle breathing, attack
    /// lunges, hit shakes, flashes, pops and death fades. The asset pack has
    /// single poses only, so motion is procedural.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AnimationManager : ManagerBase<AnimationManager>
    {
        private readonly Dictionary<Transform, Coroutine> _idle = new Dictionary<Transform, Coroutine>();

        public Coroutine Run(IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        /// <summary>Gentle up-down bob plus breathing scale, until stopped.</summary>
        public void StartIdle(RectTransform target, float amplitude = 8f, float period = 2.4f)
        {
            if (target == null)
            {
                return;
            }

            StopIdle(target);
            _idle[target] = StartCoroutine(IdleRoutine(target, amplitude, period));
        }

        public void StopIdle(RectTransform target)
        {
            if (target != null && _idle.TryGetValue(target, out Coroutine routine))
            {
                if (routine != null)
                {
                    StopCoroutine(routine);
                }

                _idle.Remove(target);
            }
        }

        private static IEnumerator IdleRoutine(RectTransform target, float amplitude, float period)
        {
            Vector2 origin = target.anchoredPosition;
            Vector3 scale = target.localScale;
            float phase = Random.value * Mathf.PI * 2f;
            while (target != null)
            {
                phase += Time.deltaTime * Mathf.PI * 2f / period;
                target.anchoredPosition = origin + new Vector2(0f, Mathf.Sin(phase) * amplitude);
                float breath = 1f + Mathf.Sin(phase * 0.5f) * 0.012f;
                target.localScale = new Vector3(scale.x * breath, scale.y * (2f - breath), scale.z);
                yield return null;
            }
        }

        /// <summary>Dash toward a direction and back.</summary>
        public IEnumerator Lunge(RectTransform target, Vector2 direction, float distance = 120f, float duration = 0.32f)
        {
            if (target == null)
            {
                yield break;
            }

            Vector2 origin = target.anchoredPosition;
            Vector2 peak = origin + direction.normalized * distance;
            float half = duration * 0.4f;
            yield return Tweens.Run(half, Ease.OutQuad, t => target.anchoredPosition = Vector2.LerpUnclamped(origin, peak, t), () => target != null);
            yield return Tweens.Run(duration - half, Ease.InOutQuad, t => target.anchoredPosition = Vector2.LerpUnclamped(peak, origin, t), () => target != null);
        }

        public IEnumerator Shake(RectTransform target, float strength = 18f, float duration = 0.3f)
        {
            if (target == null)
            {
                yield break;
            }

            Vector2 origin = target.anchoredPosition;
            float elapsed = 0f;
            while (elapsed < duration && target != null)
            {
                float falloff = 1f - elapsed / duration;
                target.anchoredPosition = origin + Random.insideUnitCircle * strength * falloff;
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (target != null)
            {
                target.anchoredPosition = origin;
            }
        }

        /// <summary>Tints a graphic and fades it back to its original color.</summary>
        public IEnumerator Flash(Graphic graphic, Color flashColor, float duration = 0.25f)
        {
            if (graphic == null)
            {
                yield break;
            }

            Color original = graphic.color;
            graphic.color = flashColor;
            yield return Tweens.Color(graphic, original, duration);
        }

        public IEnumerator Pop(Transform target, float peak = 1.2f, float duration = 0.3f)
        {
            if (target == null)
            {
                yield break;
            }

            Vector3 baseScale = target.localScale;
            yield return Tweens.Scale(target, baseScale * peak, duration * 0.4f, Ease.OutQuad);
            yield return Tweens.Scale(target, baseScale, duration * 0.6f, Ease.OutBack);
        }

        /// <summary>Shrinks and fades a defeated character.</summary>
        public IEnumerator Defeat(RectTransform target, Graphic graphic, float duration = 0.7f)
        {
            if (target == null)
            {
                yield break;
            }

            StopIdle(target);
            Vector3 scale = target.localScale;
            Color color = graphic != null ? graphic.color : Color.white;
            yield return Tweens.Run(duration, Ease.InQuad, t =>
            {
                target.localScale = scale * (1f - 0.3f * t);
                if (graphic != null)
                {
                    graphic.color = new Color(color.r, color.g * (1f - t * 0.5f), color.b * (1f - t * 0.5f), 1f - t);
                }
            }, () => target != null);
        }

        public IEnumerator SlideIn(RectTransform target, Vector2 offset, float duration = 0.45f)
        {
            if (target == null)
            {
                yield break;
            }

            Vector2 destination = target.anchoredPosition;
            target.anchoredPosition = destination + offset;
            yield return Tweens.Move(target, destination, duration, Ease.OutBack);
        }
    }
}

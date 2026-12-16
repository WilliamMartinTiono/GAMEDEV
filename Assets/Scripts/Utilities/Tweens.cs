using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Utilities
{
    public enum Ease
    {
        Linear,
        OutQuad,
        InQuad,
        InOutQuad,
        OutBack,
        OutBounce
    }

    /// <summary>
    /// Allocation-light coroutine tweens. Every routine stops quietly when its
    /// target is destroyed, so a scene change mid-tween never throws.
    /// </summary>
    public static class Tweens
    {
        public static float Evaluate(Ease ease, float t)
        {
            t = Mathf.Clamp01(t);
            switch (ease)
            {
                case Ease.OutQuad:
                    return 1f - (1f - t) * (1f - t);
                case Ease.InQuad:
                    return t * t;
                case Ease.InOutQuad:
                    return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
                case Ease.OutBack:
                    const float c1 = 1.70158f;
                    const float c3 = c1 + 1f;
                    return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
                case Ease.OutBounce:
                    return OutBounce(t);
                default:
                    return t;
            }
        }

        private static float OutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (t < 1f / d1)
            {
                return n1 * t * t;
            }

            if (t < 2f / d1)
            {
                t -= 1.5f / d1;
                return n1 * t * t + 0.75f;
            }

            if (t < 2.5f / d1)
            {
                t -= 2.25f / d1;
                return n1 * t * t + 0.9375f;
            }

            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }

        private static float Delta(bool unscaled)
        {
            return unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
        }

        /// <summary>Runs <paramref name="step"/> with an eased 0..1 value.</summary>
        public static IEnumerator Run(float duration, Ease ease, Action<float> step, Func<bool> alive, bool unscaled = false)
        {
            if (duration <= 0f)
            {
                if (alive == null || alive())
                {
                    step(1f);
                }

                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (alive != null && !alive())
                {
                    yield break;
                }

                step(Evaluate(ease, elapsed / duration));
                yield return null;
                elapsed += Delta(unscaled);
            }

            if (alive == null || alive())
            {
                step(1f);
            }
        }

        public static IEnumerator Move(RectTransform target, Vector2 to, float duration, Ease ease, float delay = 0f)
        {
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            if (target == null)
            {
                yield break;
            }

            Vector2 from = target.anchoredPosition;
            yield return Run(duration, ease, t => target.anchoredPosition = Vector2.LerpUnclamped(from, to, t), () => target != null);
        }

        public static IEnumerator Scale(Transform target, Vector3 to, float duration, Ease ease, bool unscaled = false)
        {
            if (target == null)
            {
                yield break;
            }

            Vector3 from = target.localScale;
            yield return Run(duration, ease, t => target.localScale = Vector3.LerpUnclamped(from, to, t), () => target != null, unscaled);
        }

        public static IEnumerator Fade(CanvasGroup group, float to, float duration, bool unscaled = true)
        {
            if (group == null)
            {
                yield break;
            }

            float from = group.alpha;
            yield return Run(duration, Ease.Linear, t => group.alpha = Mathf.Lerp(from, to, t), () => group != null, unscaled);
        }

        public static IEnumerator Color(Graphic graphic, Color to, float duration, bool unscaled = false)
        {
            if (graphic == null)
            {
                yield break;
            }

            Color from = graphic.color;
            yield return Run(duration, Ease.Linear, t => graphic.color = UnityEngine.Color.LerpUnclamped(from, to, t), () => graphic != null, unscaled);
        }
    }
}

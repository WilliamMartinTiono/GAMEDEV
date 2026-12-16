using System.Collections;
using Lexoria.UI;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Managers
{
    /// <summary>
    /// Battle-scene juice: floating numbers, callouts, bursts, particle sprays,
    /// screen flash, trauma-based screen shake, punch zoom and hit pause.
    /// </summary>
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

        [Header("Shake")]
        [Tooltip("Largest screen offset in canvas units at full trauma.")]
        [Min(0f)]
        [SerializeField] private float _maxShake = 34f;

        [Tooltip("Trauma lost per second.")]
        [Min(0.1f)]
        [SerializeField] private float _shakeDecay = 2.4f;

        private const int ParticlePoolSize = 96;

        private readonly System.Collections.Generic.Stack<Image> _particlePool = new System.Collections.Generic.Stack<Image>();
        private Vector2 _shakeHome;
        private Vector3 _zoomHome = Vector3.one;
        private bool _homeCaptured;
        private float _trauma;
        private float _zoom;
        private float _noiseSeed;
        private int _hitPauseDepth;

        protected override void OnInitialize()
        {
            _noiseSeed = Random.value * 100f;
            CaptureHome();
        }

        private void CaptureHome()
        {
            if (_shakeTarget != null && !_homeCaptured)
            {
                _shakeHome = _shakeTarget.anchoredPosition;
                _zoomHome = _shakeTarget.localScale;
                _homeCaptured = true;
            }
        }

        private void Update()
        {
            if (_shakeTarget == null)
            {
                return;
            }

            CaptureHome();
            float dt = Time.unscaledDeltaTime;
            if (_trauma > 0f || _zoom > 0f)
            {
                _trauma = Mathf.Max(0f, _trauma - _shakeDecay * dt);
                _zoom = Mathf.Max(0f, _zoom - 3f * dt);
                float power = _trauma * _trauma * _maxShake;
                float t = Time.unscaledTime * 28f;
                var offset = new Vector2(
                    (Mathf.PerlinNoise(_noiseSeed, t) - 0.5f) * 2f,
                    (Mathf.PerlinNoise(_noiseSeed + 7.3f, t) - 0.5f) * 2f);
                _shakeTarget.anchoredPosition = _shakeHome + offset * power;
                _shakeTarget.localScale = _zoomHome * (1f + 0.05f * _zoom * _zoom);
            }
            else if (_shakeTarget.anchoredPosition != _shakeHome)
            {
                _shakeTarget.anchoredPosition = _shakeHome;
                _shakeTarget.localScale = _zoomHome;
            }
        }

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

        /// <summary>
        /// Adds screen shake. Strength is in the old pixel scale (10 = light hit,
        /// 20+ = heavy); shakes add up and always settle back to the rest position.
        /// </summary>
        public void Shake(float strength = 14f, float duration = 0.25f)
        {
            float add = Mathf.Clamp01(strength / _maxShake) * Mathf.Clamp(duration / 0.25f, 0.6f, 1.6f);
            _trauma = Mathf.Clamp01(_trauma + add * 0.75f);
        }

        /// <summary>Quick zoom-in punch on the battle view (crits, big words).</summary>
        public void PunchZoom(float amount = 1f)
        {
            _zoom = Mathf.Clamp(_zoom + amount, 0f, 1.5f);
        }

        /// <summary>
        /// Freezes the action for a moment so heavy hits land. Uses real time and
        /// never overrides the pause menu (which sets the time scale to 0).
        /// </summary>
        public void HitPause(float seconds = 0.07f)
        {
            if (seconds > 0f && Time.timeScale > 0f)
            {
                StartCoroutine(HitPauseRoutine(seconds));
            }
        }

        private IEnumerator HitPauseRoutine(float seconds)
        {
            _hitPauseDepth++;
            Time.timeScale = 0.02f;
            yield return new WaitForSecondsRealtime(seconds);
            _hitPauseDepth--;
            if (_hitPauseDepth == 0 && Time.timeScale > 0f)
            {
                Time.timeScale = 1f;
            }
        }

        protected override void OnShutdown()
        {
            if (_hitPauseDepth > 0 && Time.timeScale > 0f)
            {
                Time.timeScale = 1f;
            }
        }

        /// <summary>Large text that punches in at a canvas position (word praise, combos).</summary>
        public void Callout(Vector3 worldPosition, string text, Color color, float scale = 1.6f)
        {
            SpawnText(worldPosition, text, color, scale);
        }

        /// <summary>Spray of glowing sparks with gravity.</summary>
        public void Sparks(Vector3 worldPosition, Color color, int count = 16, float speed = 520f, float size = 26f)
        {
            if (_effectsRoot == null || _burstSprite == null)
            {
                return;
            }

            Vector2 origin = _effectsRoot.InverseTransformPoint(worldPosition);
            for (int i = 0; i < count; i++)
            {
                Image spark = TakeParticle();
                if (spark == null)
                {
                    return;
                }

                float angle = Random.Range(0f, Mathf.PI * 2f);
                float velocity = speed * Random.Range(0.45f, 1f);
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.8f + 0.35f);
                float particleSize = size * Random.Range(0.6f, 1.25f);
                StartCoroutine(SparkRoutine(spark, origin, direction * velocity, particleSize, color, Random.Range(0.45f, 0.8f)));
            }
        }

        /// <summary>Sparks that fly from one point to another (word energy hitting the enemy).</summary>
        public void Stream(Vector3 fromWorld, Vector3 toWorld, Color color, int count = 10, float duration = 0.35f)
        {
            if (_effectsRoot == null || _burstSprite == null)
            {
                return;
            }

            Vector2 from = _effectsRoot.InverseTransformPoint(fromWorld);
            Vector2 to = _effectsRoot.InverseTransformPoint(toWorld);
            for (int i = 0; i < count; i++)
            {
                Image spark = TakeParticle();
                if (spark == null)
                {
                    return;
                }

                Vector2 bend = new Vector2(Random.Range(-160f, 160f), Random.Range(80f, 260f));
                StartCoroutine(StreamRoutine(spark, from, to, bend, color, duration * Random.Range(0.8f, 1.2f), i * 0.02f));
            }
        }

        private Image TakeParticle()
        {
            if (_particlePool.Count > 0)
            {
                Image pooled = _particlePool.Pop();
                if (pooled != null)
                {
                    pooled.gameObject.SetActive(true);
                    return pooled;
                }
            }

            var go = new GameObject("Spark", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(_effectsRoot, false);
            var image = go.GetComponent<Image>();
            image.sprite = _burstSprite;
            image.raycastTarget = false;
            return image;
        }

        private void ReturnParticle(Image image)
        {
            if (image == null)
            {
                return;
            }

            if (_particlePool.Count >= ParticlePoolSize)
            {
                Destroy(image.gameObject);
                return;
            }

            image.gameObject.SetActive(false);
            _particlePool.Push(image);
        }

        private IEnumerator SparkRoutine(Image spark, Vector2 origin, Vector2 velocity, float size, Color color, float life)
        {
            RectTransform rect = spark.rectTransform;
            rect.anchoredPosition = origin;
            rect.sizeDelta = new Vector2(size, size);
            Vector2 position = origin;
            float elapsed = 0f;
            while (elapsed < life && spark != null)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                velocity += new Vector2(0f, -1300f) * dt;
                velocity *= 1f - 1.5f * dt;
                position += velocity * dt;
                float k = elapsed / life;
                rect.anchoredPosition = position;
                rect.localScale = Vector3.one * (1f - k * 0.7f);
                spark.color = new Color(color.r, color.g, color.b, color.a * (1f - k * k));
                yield return null;
            }

            ReturnParticle(spark);
        }

        private IEnumerator StreamRoutine(Image spark, Vector2 from, Vector2 to, Vector2 bend, Color color, float duration, float delay)
        {
            RectTransform rect = spark.rectTransform;
            rect.sizeDelta = new Vector2(30f, 30f);
            rect.anchoredPosition = from;
            spark.color = new Color(color.r, color.g, color.b, 0f);
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            Vector2 control = (from + to) * 0.5f + bend;
            float elapsed = 0f;
            while (elapsed < duration && spark != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = t * t;
                Vector2 a = Vector2.Lerp(from, control, eased);
                Vector2 b = Vector2.Lerp(control, to, eased);
                rect.anchoredPosition = Vector2.Lerp(a, b, eased);
                rect.localScale = Vector3.one * Mathf.Lerp(1.2f, 0.6f, t);
                spark.color = new Color(color.r, color.g, color.b, color.a * Mathf.Min(1f, t * 6f));
                yield return null;
            }

            ReturnParticle(spark);
        }
    }
}

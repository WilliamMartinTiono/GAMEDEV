using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// Keeps the battle backdrop alive: a slow drifting zoom on the background
    /// art and glowing motes (fireflies, ink sparks) floating up through the scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BattleAmbience : MonoBehaviour
    {
        [SerializeField] private RectTransform _background;
        [SerializeField] private RectTransform _motesRoot;
        [SerializeField] private Sprite _moteSprite;

        [Range(0, 80)]
        [SerializeField] private int _moteCount = 28;

        [SerializeField] private Color _moteColor = new Color(0.75f, 1f, 0.85f, 0.8f);

        [Tooltip("Seconds for one full drift cycle of the background.")]
        [Min(5f)]
        [SerializeField] private float _driftPeriod = 26f;

        private sealed class Mote
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Position;
            public float Speed;
            public float Sway;
            public float Phase;
            public float Size;
            public float Twinkle;
        }

        private readonly List<Mote> _motes = new List<Mote>();
        private Vector3 _backgroundScale = Vector3.one;
        private Vector2 _backgroundPosition;
        private Vector2 _area;

        /// <summary>Chapter tint for the motes (green forest, gold desert, red fire...).</summary>
        public void SetColor(Color color)
        {
            _moteColor = new Color(color.r, color.g, color.b, _moteColor.a);
            foreach (Mote mote in _motes)
            {
                mote.Image.color = _moteColor;
            }
        }

        private void Start()
        {
            if (_background != null)
            {
                _backgroundScale = _background.localScale;
                _backgroundPosition = _background.anchoredPosition;
            }

            RectTransform root = _motesRoot != null ? _motesRoot : (RectTransform)transform;
            _area = root.rect.size;
            if (_area.x < 1f)
            {
                _area = new Vector2(1920f, 1080f);
            }

            if (_moteSprite == null)
            {
                return;
            }

            for (int i = 0; i < _moteCount; i++)
            {
                var go = new GameObject("Mote", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(root, false);
                var image = go.GetComponent<Image>();
                image.sprite = _moteSprite;
                image.raycastTarget = false;
                image.color = _moteColor;
                var mote = new Mote
                {
                    Rect = (RectTransform)go.transform,
                    Image = image,
                    Speed = Random.Range(18f, 55f),
                    Sway = Random.Range(12f, 40f),
                    Phase = Random.value * 10f,
                    Size = Random.Range(10f, 30f),
                    Twinkle = Random.Range(1.5f, 4f)
                };
                Respawn(mote, true);
                _motes.Add(mote);
            }
        }

        private void Respawn(Mote mote, bool anywhere)
        {
            mote.Position = new Vector2(
                Random.Range(-0.5f, 0.5f) * _area.x,
                anywhere ? Random.Range(-0.5f, 0.5f) * _area.y : -0.5f * _area.y - 20f);
            mote.Rect.sizeDelta = new Vector2(mote.Size, mote.Size);
        }

        private void Update()
        {
            float t = Time.time;
            if (_background != null)
            {
                float k = t * Mathf.PI * 2f / _driftPeriod;
                _background.localScale = _backgroundScale * (1.015f + 0.015f * Mathf.Sin(k));
                _background.anchoredPosition = _backgroundPosition + new Vector2(Mathf.Sin(k * 0.5f) * 18f, Mathf.Cos(k * 0.7f) * 8f);
            }

            float dt = Time.deltaTime;
            foreach (Mote mote in _motes)
            {
                mote.Position.y += mote.Speed * dt;
                if (mote.Position.y > 0.5f * _area.y + 20f)
                {
                    Respawn(mote, false);
                }

                float sway = Mathf.Sin(t * 0.8f + mote.Phase) * mote.Sway;
                mote.Rect.anchoredPosition = new Vector2(mote.Position.x + sway, mote.Position.y);
                float glow = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(t * mote.Twinkle + mote.Phase));
                mote.Image.color = new Color(_moteColor.r, _moteColor.g, _moteColor.b, _moteColor.a * glow);
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Characters
{
    /// <summary>
    /// Brings a single-pose character sprite to life without extra frames.
    /// The sprite quad is cut into a grid and bent every frame: the feet stay
    /// planted while the body breathes, sways and leans into attacks or
    /// recoils from hits. Offsets snap to the art's own pixel size so the
    /// motion keeps a pixel-art look; an optional frame rate can step it.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    [DisallowMultipleComponent]
    public sealed class SpriteMotion : BaseMeshEffect
    {
        [Header("Mesh")]
        [Range(1, 16)]
        [SerializeField] private int _columns = 4;

        [Range(1, 24)]
        [SerializeField] private int _rows = 10;

        [Header("Idle")]
        [Tooltip("Seconds for one breath.")]
        [Min(0.2f)]
        [SerializeField] private float _breathPeriod = 1.6f;

        [Tooltip("Vertical stretch of a breath, as a share of the height.")]
        [Range(0f, 0.15f)]
        [SerializeField] private float _breathAmount = 0.035f;

        [Tooltip("Sideways sway of the head, as a share of the width.")]
        [Range(0f, 0.15f)]
        [SerializeField] private float _swayAmount = 0.03f;

        [Tooltip("Small ripple along the body (hair, cloth, wings).")]
        [Range(0f, 0.1f)]
        [SerializeField] private float _rippleAmount = 0.012f;

        [Header("Pixel feel")]
        [Tooltip("Animation frames per second. 0 = smooth (every frame).")]
        [Range(0f, 60f)]
        [SerializeField] private float _frameRate = 0f;

        [Tooltip("Snap every offset to whole art pixels.")]
        [SerializeField] private bool _pixelSnap = true;

        [Header("Actions")]
        [Tooltip("True when the art faces right (attacks toward +X).")]
        [SerializeField] private bool _facesRight = true;

        [Range(0f, 0.5f)]
        [SerializeField] private float _leanAmount = 0.16f;

        [Range(0f, 0.5f)]
        [SerializeField] private float _squashAmount = 0.16f;

        private const float NoEvent = -100f;

        private float _time;
        private float _phase = -1f;
        private float _lastStep = -1f;
        private float _attackStart = NoEvent;
        private float _hitStart = NoEvent;
        private float _castStart = NoEvent;
        private float _deathStart = NoEvent;
        private float _hopStart = NoEvent;
        private float _chargeStart = NoEvent;
        private bool _charging;
        private bool _hopping;
        private bool _idle = true;
        private float _hop;
        private float _trembleX;

        private float _lean;
        private float _squash;
        private float _breath;
        private float _sway;
        private float _ripple;

        public bool FacesRight
        {
            get => _facesRight;
            set => _facesRight = value;
        }

        /// <summary>Turns the breathing and swaying on or off (actions still play).</summary>
        public void SetIdle(bool idle)
        {
            _idle = idle;
            Dirty();
        }

        /// <summary>Wind up, then lean hard toward the target.</summary>
        public void PlayAttack()
        {
            _attackStart = _time;
        }

        /// <summary>Squash down and recoil away from the attacker.</summary>
        public void PlayHit()
        {
            _hitStart = _time;
        }

        /// <summary>Stretch up, as when casting a skill or receiving a buff.</summary>
        public void PlayCast()
        {
            _castStart = _time;
        }

        /// <summary>Crouch, lean back and tremble until <see cref="EndCharge"/> (enemy wind-up).</summary>
        public void BeginCharge()
        {
            _charging = true;
            _chargeStart = _time;
        }

        public void EndCharge()
        {
            _charging = false;
        }

        /// <summary>Happy hops until <see cref="StopHops"/> (victory).</summary>
        public void StartHops()
        {
            _hopping = true;
            _hopStart = _time;
        }

        public void StopHops()
        {
            _hopping = false;
        }

        /// <summary>Topple backwards and sag; holds the last pose.</summary>
        public void PlayDeath()
        {
            _idle = false;
            _charging = false;
            _hopping = false;
            _deathStart = _time;
        }

        /// <summary>Clears every action and returns to idle (new battle, revived view).</summary>
        public void ResetPose()
        {
            _attackStart = _hitStart = _castStart = _deathStart = NoEvent;
            _charging = false;
            _hopping = false;
            _idle = true;
            _lastStep = -1f;
        }

        private void Update()
        {
            if (graphic == null)
            {
                return;
            }

            if (_phase < 0f)
            {
                _phase = Random.value * 10f;
            }

            _time += Time.deltaTime;
            float step = _frameRate > 0f ? Mathf.Floor(_time * _frameRate) / _frameRate : _time;
            if (Mathf.Approximately(step, _lastStep))
            {
                return;
            }

            _lastStep = step;
            Evaluate(step);
            graphic.SetVerticesDirty();
        }

        private void Dirty()
        {
            if (graphic != null)
            {
                graphic.SetVerticesDirty();
            }
        }

        private void Evaluate(float t)
        {
            float idle = _idle ? 1f : 0f;
            float cycle = (t + _phase) * Mathf.PI * 2f;
            _breath = idle * Mathf.Sin(cycle / _breathPeriod);
            _sway = idle * Mathf.Sin(cycle / (_breathPeriod * 1.7f));
            _ripple = idle * Mathf.Sin(cycle / (_breathPeriod * 0.45f));

            _lean = 0f;
            _squash = 0f;

            // Attack: short wind-up backwards, a strong lean forward, then settle.
            float a = t - _attackStart;
            if (a >= 0f && a < 0.7f)
            {
                if (a < 0.12f)
                {
                    _lean = -0.45f * (a / 0.12f);
                    _squash = 0.35f * (a / 0.12f);
                }
                else if (a < 0.24f)
                {
                    float k = (a - 0.12f) / 0.12f;
                    _lean = Mathf.Lerp(-0.45f, 1f, k);
                    _squash = Mathf.Lerp(0.35f, -0.4f, k);
                }
                else
                {
                    float k = (a - 0.24f) / 0.46f;
                    float settle = Mathf.Cos(k * Mathf.PI * 2.5f) * (1f - k);
                    _lean = settle;
                    _squash = -0.4f * (1f - k) * (1f - k);
                }
            }

            // Hit: squash and bend away, with a wobble that dies out.
            float h = t - _hitStart;
            if (h >= 0f && h < 0.6f)
            {
                float decay = Mathf.Exp(-h * 7f);
                float wobble = Mathf.Cos(h * 32f);
                _squash += decay * (0.8f + 0.4f * wobble);
                _lean += -0.7f * decay * (0.6f + 0.4f * wobble);
            }

            // Cast: stretch up, then settle.
            float c = t - _castStart;
            if (c >= 0f && c < 0.5f)
            {
                _squash += -Mathf.Sin(c / 0.5f * Mathf.PI) * 0.7f;
            }

            // Charge: crouch and lean back, trembling harder as it builds.
            _trembleX = 0f;
            if (_charging)
            {
                float k = Mathf.Clamp01((t - _chargeStart) / 0.35f);
                _lean += -0.45f * k;
                _squash += 0.45f * k;
                _trembleX = Mathf.Sin(t * 75f) * 0.014f * k;
            }

            // Victory hops: up with a stretch, land with a squash.
            _hop = 0f;
            if (_hopping)
            {
                float hopPhase = ((t - _hopStart) % 0.6f) / 0.6f;
                if (hopPhase < 0.7f)
                {
                    float air = hopPhase / 0.7f;
                    _hop = Mathf.Sin(air * Mathf.PI);
                    _squash += -0.5f * Mathf.Sin(air * Mathf.PI * 0.5f) * (1f - air);
                }
                else
                {
                    _squash += Mathf.Sin((hopPhase - 0.7f) / 0.3f * Mathf.PI) * 0.7f;
                }
            }

            // Death: topple back and sag, then hold.
            float d = t - _deathStart;
            if (_deathStart > NoEvent && d >= 0f)
            {
                float k = Mathf.Clamp01(d / 0.45f);
                float eased = k * k * (3f - 2f * k);
                _lean += -1.4f * eased;
                _squash += 1.6f * eased;
            }
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0)
            {
                return;
            }

            if (vh.currentVertCount == 4)
            {
                Subdivide(vh);
                return;
            }

            // Tight sprite meshes: bend the vertices that already exist.
            GetBounds(vh, out Vector2 min, out Vector2 max);
            float pixel = ArtPixelSize(max - min);
            var vertex = new UIVertex();
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                vertex.position = Deform(vertex.position, min, max, pixel);
                vh.SetUIVertex(vertex, i);
            }
        }

        private void Subdivide(VertexHelper vh)
        {
            var corners = new UIVertex[4];
            for (int i = 0; i < 4; i++)
            {
                vh.PopulateUIVertex(ref corners[i], i);
            }

            GetBounds(vh, out Vector2 min, out Vector2 max);
            UIVertex bottomLeft = Corner(corners, min.x, min.y);
            UIVertex topLeft = Corner(corners, min.x, max.y);
            UIVertex topRight = Corner(corners, max.x, max.y);
            UIVertex bottomRight = Corner(corners, max.x, min.y);
            float pixel = ArtPixelSize(max - min);

            vh.Clear();
            int columns = Mathf.Max(1, _columns);
            int rows = Mathf.Max(1, _rows);
            for (int r = 0; r <= rows; r++)
            {
                float v = r / (float)rows;
                UIVertex left = Lerp(bottomLeft, topLeft, v);
                UIVertex right = Lerp(bottomRight, topRight, v);
                for (int c = 0; c <= columns; c++)
                {
                    UIVertex vertex = Lerp(left, right, c / (float)columns);
                    vertex.position = Deform(vertex.position, min, max, pixel);
                    vh.AddVert(vertex);
                }
            }

            int stride = columns + 1;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    int i0 = r * stride + c;
                    int i1 = i0 + stride;
                    vh.AddTriangle(i0, i1, i1 + 1);
                    vh.AddTriangle(i1 + 1, i0 + 1, i0);
                }
            }
        }

        private Vector3 Deform(Vector3 position, Vector2 min, Vector2 max, float pixel)
        {
            Vector2 size = max - min;
            if (size.x <= 0f || size.y <= 0f)
            {
                return position;
            }

            float u = (position.x - min.x) / size.x;
            float v = (position.y - min.y) / size.y;
            float centerX = (min.x + max.x) * 0.5f;
            float dir = _facesRight ? 1f : -1f;
            float bend = v * v;

            // Breathing and squash: height changes, width answers in the opposite way.
            float stretch = _breath * _breathAmount - _squash * _squashAmount;
            float dy = (position.y - min.y) * stretch;
            float dx = (position.x - centerX) * (-stretch * 0.6f) * (0.4f + 0.6f * v);

            // Sway, ripple and lean bend the upper body while the feet stay put.
            dx += size.x * _swayAmount * _sway * bend;
            dx += size.x * _rippleAmount * _ripple * Mathf.Sin(v * 6f + u * 2f) * v;
            dx += size.x * _leanAmount * _lean * dir * bend;
            dy -= size.y * 0.04f * Mathf.Abs(_lean) * bend;
            dx += size.x * _trembleX * v;
            dy += size.y * 0.13f * _hop;

            if (_pixelSnap && pixel > 0f)
            {
                dx = Mathf.Round(dx / pixel) * pixel;
                dy = Mathf.Round(dy / pixel) * pixel;
            }

            return new Vector3(position.x + dx, position.y + dy, position.z);
        }

        /// <summary>On-screen size of one pixel of the source art.</summary>
        private float ArtPixelSize(Vector2 drawnSize)
        {
            var image = graphic as Image;
            if (image == null || image.sprite == null || image.sprite.rect.width <= 0f)
            {
                return 0f;
            }

            return drawnSize.x / image.sprite.rect.width;
        }

        private static void GetBounds(VertexHelper vh, out Vector2 min, out Vector2 max)
        {
            min = new Vector2(float.MaxValue, float.MaxValue);
            max = new Vector2(float.MinValue, float.MinValue);
            var vertex = new UIVertex();
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                min = Vector2.Min(min, vertex.position);
                max = Vector2.Max(max, vertex.position);
            }
        }

        private static UIVertex Corner(UIVertex[] corners, float x, float y)
        {
            UIVertex best = corners[0];
            float bestDistance = float.MaxValue;
            for (int i = 0; i < corners.Length; i++)
            {
                float distance = Mathf.Abs(corners[i].position.x - x) + Mathf.Abs(corners[i].position.y - y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = corners[i];
                }
            }

            return best;
        }

        private static UIVertex Lerp(UIVertex a, UIVertex b, float t)
        {
            var result = a;
            result.position = Vector3.Lerp(a.position, b.position, t);
            result.color = Color32.Lerp(a.color, b.color, t);
            result.uv0 = Vector4.Lerp(a.uv0, b.uv0, t);
            result.uv1 = Vector4.Lerp(a.uv1, b.uv1, t);
            return result;
        }
    }
}

using System.Collections;
using Lexoria.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Characters
{
    /// <summary>
    /// Battle presentation of the hero, a companion, an enemy or a boss.
    /// The root moves for lunges and shakes. The sprite itself is animated by
    /// <see cref="SpriteMotion"/> (breathing, sway, attack lean, hit squash),
    /// so the character stands on the ground instead of floating.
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
        [SerializeField] private SpriteMotion _motion;

        [Tooltip("Optional frame animation on the Sprite child. Used when the character has an Animator Controller.")]
        [SerializeField] private Animator _animator;

        [Tooltip("True when the art faces right (attacks toward +X).")]
        [SerializeField] private bool _facesRight = true;

        private RectTransform _rect;
        private Vector2 _homePosition;
        private Coroutine _auraRoutine;
        private readonly System.Collections.Generic.HashSet<int> _parameters = new System.Collections.Generic.HashSet<int>();

        public static class AnimatorParams
        {
            public static readonly int Attack = Animator.StringToHash("Attack");
            public static readonly int Hit = Animator.StringToHash("Hit");
            public static readonly int Skill = Animator.StringToHash("Skill");
            public static readonly int Death = Animator.StringToHash("Death");
            public static readonly int Victory = Animator.StringToHash("Victory");
            public static readonly int Charge = Animator.StringToHash("Charge");
            public static readonly int Special = Animator.StringToHash("Special");
            public static readonly int Phase = Animator.StringToHash("Phase");
            public static readonly int Moving = Animator.StringToHash("Moving");
        }

        /// <summary>True when frame animation (sprite sheets) drives this character.</summary>
        public bool IsFrameAnimated => _animator != null && _animator.enabled && _animator.runtimeAnimatorController != null;

        public RectTransform Rect => _rect != null ? _rect : (_rect = (RectTransform)transform);
        public RectTransform Body => _body;
        public Image Image => _image;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _homePosition = _rect.anchoredPosition;
        }

        public void Setup(Sprite sprite, float scale = 1f, RuntimeAnimatorController controller = null)
        {
            gameObject.SetActive(true);
            SetupAnimator(controller);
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

            if (_motion != null)
            {
                _motion.FacesRight = _facesRight;
                _motion.ResetPose();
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

        private void SetupAnimator(RuntimeAnimatorController controller)
        {
            _parameters.Clear();
            if (_animator == null)
            {
                return;
            }

            _animator.runtimeAnimatorController = controller;
            _animator.enabled = controller != null;

            // Hand-drawn frames replace the procedural bending.
            if (_motion != null)
            {
                _motion.enabled = controller == null;
            }

            if (controller == null)
            {
                return;
            }

            _animator.Rebind();
            foreach (AnimatorControllerParameter parameter in _animator.parameters)
            {
                _parameters.Add(parameter.nameHash);
            }
        }

        /// <summary>Fires an Animator trigger if the controller has it. Returns true when it did.</summary>
        private bool Trigger(int id)
        {
            if (!IsFrameAnimated || !_parameters.Contains(id))
            {
                return false;
            }

            _animator.SetTrigger(id);
            return true;
        }

        public void SetMoving(bool moving)
        {
            if (IsFrameAnimated && _parameters.Contains(AnimatorParams.Moving))
            {
                _animator.SetBool(AnimatorParams.Moving, moving);
            }
        }

        /// <summary>Boss phase change: animator clip if present, otherwise a big flash and pop.</summary>
        public IEnumerator PlayPhaseTransition(Color color)
        {
            Trigger(AnimatorParams.Phase);
            if (_motion != null)
            {
                _motion.PlayCast();
            }

            if (AnimationManager.Exists)
            {
                AnimationManager.Instance.Run(AnimationManager.Instance.Flash(_image, color, 0.6f));
                yield return AnimationManager.Instance.Pop(Rect, 1.15f, 0.5f);
            }
        }

        /// <summary>Enemy wind-up before an attack. Heavy attacks charge longer.</summary>
        public IEnumerator PlayCharge(float seconds, Color glow)
        {
            Trigger(AnimatorParams.Charge);
            if (_motion != null)
            {
                _motion.BeginCharge();
            }

            if (AnimationManager.Exists && _image != null)
            {
                AnimationManager.Instance.Run(AnimationManager.Instance.Flash(_image, glow, seconds));
            }

            yield return new WaitForSeconds(seconds);
            if (_motion != null)
            {
                _motion.EndCharge();
            }
        }

        public void PlayVictory()
        {
            Trigger(AnimatorParams.Victory);
            if (_motion != null && !IsFrameAnimated)
            {
                _motion.StartHops();
            }
        }

        public void StartIdle()
        {
            if (_motion != null)
            {
                _motion.SetIdle(true);
                return;
            }

            if (AnimationManager.Exists && _body != null)
            {
                AnimationManager.Instance.StartIdle(_body);
            }
        }

        public void StopIdle()
        {
            if (_motion != null)
            {
                _motion.SetIdle(false);
            }

            if (AnimationManager.Exists && _body != null)
            {
                AnimationManager.Instance.StopIdle(_body);
            }
        }

        /// <param name="special">Boss heavy attack: uses the Special clip when the controller has one.</param>
        public IEnumerator PlayAttack(bool special = false)
        {
            if (!AnimationManager.Exists)
            {
                yield break;
            }

            bool framed = (special && Trigger(AnimatorParams.Special)) || Trigger(AnimatorParams.Attack);
            if (_motion != null && !framed)
            {
                _motion.PlayAttack();
            }

            yield return new WaitForSeconds(0.12f);
            yield return AnimationManager.Instance.Lunge(Rect, _facesRight ? Vector2.right : Vector2.left);
            Rect.anchoredPosition = _homePosition;
        }

        public IEnumerator PlayHit()
        {
            bool framed = Trigger(AnimatorParams.Hit);
            if (_motion != null && !framed)
            {
                _motion.PlayHit();
            }

            if (!AnimationManager.Exists)
            {
                yield break;
            }

            AnimationManager.Instance.Run(AnimationManager.Instance.Flash(_image, new Color(1f, 0.35f, 0.35f, 1f), 0.3f));
            yield return AnimationManager.Instance.Shake(Rect, 20f, 0.3f);
            Rect.anchoredPosition = _homePosition;
        }

        public IEnumerator PlayBuff(Color color)
        {
            bool framed = Trigger(AnimatorParams.Skill);
            if (_motion != null && !framed)
            {
                _motion.PlayCast();
            }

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
            bool framed = Trigger(AnimatorParams.Death);
            if (_motion != null && !framed)
            {
                _motion.PlayDeath();
            }

            // Let the topple (or death clip) read before fading away.
            yield return new WaitForSeconds(framed ? 0.8f : 0.45f);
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

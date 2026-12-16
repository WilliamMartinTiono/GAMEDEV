using System.Collections;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Puzzle
{
    /// <summary>
    /// View of one board tile: the chapter's letter art, a selection frame,
    /// a "u" overlay for the Qu tile and a badge for Amber or Cursed tiles.
    /// Board input is handled by the BoardManager, not by the tile.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class LetterTile : MonoBehaviour
    {
        public static readonly Color AmberTint = new Color(1f, 0.78f, 0.38f, 1f);
        public static readonly Color CursedTint = new Color(0.62f, 0.42f, 0.78f, 1f);

        [SerializeField] private Image _letterImage;
        [SerializeField] private Text _fallbackLabel;
        [SerializeField] private Text _quLabel;
        [SerializeField] private Image _selectionFrame;
        [SerializeField] private Image _modifierBadge;
        [SerializeField] private Text _modifierLabel;
        [SerializeField] private Text _valueLabel;

        private RectTransform _rect;
        private Color _tint = Color.white;
        private bool _selected;
        private Coroutine _moveRoutine;
        private Coroutine _scaleRoutine;

        public BoardTile Tile { get; private set; }
        public RectTransform Rect => _rect != null ? _rect : (_rect = (RectTransform)transform);

        private void Awake()
        {
            _rect = (RectTransform)transform;
            if (_selectionFrame != null)
            {
                _selectionFrame.enabled = false;
            }
        }

        public void Bind(BoardTile tile, Sprite sprite)
        {
            Tile = tile;
            bool hasSprite = sprite != null;
            if (_letterImage != null)
            {
                _letterImage.sprite = sprite;
                _letterImage.color = hasSprite ? Color.white : new Color(0.93f, 0.87f, 0.74f, 1f);
            }

            if (_fallbackLabel != null)
            {
                _fallbackLabel.gameObject.SetActive(!hasSprite);
                _fallbackLabel.text = tile.Data.IsQu ? "Qu" : tile.Data.Letter;
            }

            if (_quLabel != null)
            {
                _quLabel.gameObject.SetActive(hasSprite && tile.Data.IsQu);
            }

            if (_valueLabel != null)
            {
                _valueLabel.text = tile.Data.Value > 1 ? tile.Data.Value.ToString() : string.Empty;
            }

            RefreshModifier();
            SetSelected(false, Color.clear);
            Rect.localScale = Vector3.one;
        }

        public void RefreshModifier()
        {
            if (Tile == null)
            {
                return;
            }

            Color tint = Color.white;
            string badge = string.Empty;
            switch (Tile.Modifier)
            {
                case TileModifier.Amber:
                    tint = AmberTint;
                    badge = "+";
                    break;
                case TileModifier.Cursed:
                    tint = CursedTint;
                    badge = "-";
                    break;
                case TileModifier.Locked:
                    tint = LockedTint;
                    badge = Tile.LockTurns > 0 ? Tile.LockTurns.ToString() : "X";
                    break;
                case TileModifier.Emerald:
                    tint = EmeraldTint;
                    badge = "+";
                    break;
                case TileModifier.Ruby:
                    tint = RubyTint;
                    badge = "+";
                    break;
            }

            _tint = tint;
            ApplyTint();

            if (_modifierBadge != null)
            {
                _modifierBadge.gameObject.SetActive(Tile.Modifier != TileModifier.None);
                _modifierBadge.color = BadgeColor(Tile.Modifier);
            }

            if (_modifierLabel != null)
            {
                _modifierLabel.text = badge;
            }
        }

        private static readonly Color LockedTint = new Color(0.5f, 0.62f, 0.78f, 1f);
        private static readonly Color EmeraldTint = new Color(0.62f, 1f, 0.7f, 1f);
        private static readonly Color RubyTint = new Color(1f, 0.6f, 0.6f, 1f);

        private static Color BadgeColor(TileModifier modifier)
        {
            switch (modifier)
            {
                case TileModifier.Amber:
                    return new Color(0.95f, 0.6f, 0.1f, 1f);
                case TileModifier.Emerald:
                    return new Color(0.15f, 0.75f, 0.35f, 1f);
                case TileModifier.Ruby:
                    return new Color(0.85f, 0.15f, 0.2f, 1f);
                case TileModifier.Locked:
                    return new Color(0.35f, 0.5f, 0.75f, 1f);
                default:
                    return new Color(0.45f, 0.2f, 0.6f, 1f);
            }
        }

        /// <summary>A picked letter is lifted out of the board: faded, framed and slightly shrunk.</summary>
        public void SetSelected(bool selected, Color color)
        {
            _selected = selected;
            if (_selectionFrame != null)
            {
                _selectionFrame.enabled = selected;
                _selectionFrame.color = color;
            }

            ApplyTint();
            SetScale(TargetScale, 0.08f);
        }

        private bool _hover;

        private float TargetScale => _selected ? 0.9f : _hover ? 1.08f : 1f;

        /// <summary>Mouse-over lift so the player sees which letter a click will take.</summary>
        public void SetHover(bool hover)
        {
            if (_hover == hover)
            {
                return;
            }

            _hover = hover;
            SetScale(TargetScale, 0.08f);
        }

        private void ApplyTint()
        {
            if (_letterImage != null && _letterImage.sprite != null)
            {
                _letterImage.color = new Color(_tint.r, _tint.g, _tint.b, _selected ? 0.35f : 1f);
            }
        }

        public void SetAnchoredPosition(Vector2 position)
        {
            StopMove();
            Rect.anchoredPosition = position;
        }

        public void MoveTo(Vector2 position, float duration, float delay)
        {
            StopMove();
            _moveRoutine = StartCoroutine(Tweens.Move(Rect, position, duration, Ease.OutQuad, delay));
        }

        public IEnumerator PlayRemove()
        {
            StopScale();
            yield return Tweens.Scale(Rect, Vector3.zero, 0.16f, Ease.InQuad);
        }

        public void PlayPop()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            StopScale();
            Rect.localScale = Vector3.one * 1.3f;
            _scaleRoutine = StartCoroutine(Tweens.Scale(Rect, Vector3.one, 0.25f, Ease.OutBack));
        }

        public void PlayShake()
        {
            if (isActiveAndEnabled)
            {
                StartCoroutine(ShakeRoutine());
            }
        }

        private IEnumerator ShakeRoutine()
        {
            Vector2 origin = Rect.anchoredPosition;
            for (int i = 0; i < 6; i++)
            {
                Rect.anchoredPosition = origin + new Vector2(i % 2 == 0 ? 6f : -6f, 0f);
                yield return new WaitForSeconds(0.03f);
            }

            Rect.anchoredPosition = origin;
        }

        private void SetScale(float scale, float duration)
        {
            if (!isActiveAndEnabled)
            {
                Rect.localScale = Vector3.one * scale;
                return;
            }

            StopScale();
            _scaleRoutine = StartCoroutine(Tweens.Scale(Rect, Vector3.one * scale, duration, Ease.OutQuad));
        }

        private void StopMove()
        {
            if (_moveRoutine != null)
            {
                StopCoroutine(_moveRoutine);
                _moveRoutine = null;
            }
        }

        private void StopScale()
        {
            if (_scaleRoutine != null)
            {
                StopCoroutine(_scaleRoutine);
                _scaleRoutine = null;
            }
        }
    }
}

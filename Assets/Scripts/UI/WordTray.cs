using System;
using System.Collections.Generic;
using Lexoria.Puzzle;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// The row of picked letters above the board, in spelling order. Tapping a
    /// letter here sends it back to the board.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class WordTray : MonoBehaviour
    {
        [SerializeField] private RectTransform _slotRoot;
        [SerializeField] private Font _font;

        [Min(24f)]
        [SerializeField] private float _maxSlotSize = 64f;

        [Min(0f)]
        [SerializeField] private float _spacing = 4f;

        private readonly List<Image> _slots = new List<Image>();
        private readonly List<Text> _quLabels = new List<Text>();
        private Action<int> _onClick;

        public void SetClickHandler(Action<int> onClick)
        {
            _onClick = onClick;
        }

        public void Show(IReadOnlyList<BoardTile> tiles, Func<BoardTile, Sprite> spriteFor)
        {
            int count = tiles != null ? tiles.Count : 0;
            while (_slots.Count < count)
            {
                CreateSlot(_slots.Count);
            }

            RectTransform root = _slotRoot != null ? _slotRoot : (RectTransform)transform;
            float width = root.rect.width > 1f ? root.rect.width : 900f;
            float size = count == 0 ? _maxSlotSize : Mathf.Min(_maxSlotSize, (width - _spacing * (count - 1)) / count);
            float total = count * size + Mathf.Max(0, count - 1) * _spacing;
            float start = -total * 0.5f + size * 0.5f;

            for (int i = 0; i < _slots.Count; i++)
            {
                Image slot = _slots[i];
                bool used = i < count;
                slot.gameObject.SetActive(used);
                if (!used)
                {
                    continue;
                }

                BoardTile tile = tiles[i];
                Sprite sprite = spriteFor != null ? spriteFor(tile) : null;
                slot.sprite = sprite;
                slot.color = sprite != null ? Color.white : new Color(0.93f, 0.87f, 0.74f, 1f);
                slot.rectTransform.sizeDelta = new Vector2(size, size);
                slot.rectTransform.anchoredPosition = new Vector2(start + i * (size + _spacing), 0f);
                Text qu = _quLabels[i];
                qu.gameObject.SetActive(tile.Data.IsQu || sprite == null);
                qu.text = sprite == null ? tile.Data.Letter : "u";
                qu.fontSize = Mathf.RoundToInt(size * (sprite == null ? 0.5f : 0.32f));
                qu.rectTransform.anchoredPosition = sprite == null ? Vector2.zero : new Vector2(size * 0.25f, -size * 0.2f);
            }
        }

        private void CreateSlot(int index)
        {
            RectTransform root = _slotRoot != null ? _slotRoot : (RectTransform)transform;
            var go = new GameObject("Letter" + index, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(root, false);
            var image = go.GetComponent<Image>();
            image.preserveAspect = true;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            int captured = index;
            button.onClick.AddListener(() => _onClick?.Invoke(captured));

            var labelGo = new GameObject("Qu", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(go.transform, false);
            var label = labelGo.GetComponent<Text>();
            label.font = _font != null ? _font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.alignment = TextAnchor.MiddleCenter;
            label.fontStyle = FontStyle.Bold;
            label.color = new Color(0.35f, 0.2f, 0.05f, 1f);
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.rectTransform.sizeDelta = new Vector2(40f, 40f);

            _slots.Add(image);
            _quLabels.Add(label);
        }

        /// <summary>Small pop on the newest letter.</summary>
        public void PopLast(int count)
        {
            if (count <= 0 || count > _slots.Count || !isActiveAndEnabled)
            {
                return;
            }

            Transform slot = _slots[count - 1].transform;
            slot.localScale = Vector3.one * 1.25f;
            StartCoroutine(Tweens.Scale(slot, Vector3.one, 0.18f, Ease.OutBack));
        }
    }
}

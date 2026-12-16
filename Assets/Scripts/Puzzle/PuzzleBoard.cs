using UnityEngine;

namespace Lexoria.Puzzle
{
    /// <summary>
    /// Layout of the letter grid on the canvas: creates the tile views and maps
    /// between cells, local positions and screen positions.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class PuzzleBoard : MonoBehaviour
    {
        [SerializeField] private LetterTile _tilePrefab;
        [SerializeField] private RectTransform _tileRoot;

        [Min(16f)]
        [SerializeField] private float _cellSize = 150f;

        [Min(0f)]
        [SerializeField] private float _spacing = 10f;

        [Tooltip("Gap between the outer tiles and the board frame.")]
        [Min(0f)]
        [SerializeField] private float _margin = 10f;

        private LetterTile[,] _views;
        private Canvas _canvas;

        public int Columns { get; private set; }
        public int Rows { get; private set; }
        public float Pitch => _cellSize + _spacing;
        public RectTransform TileRoot => _tileRoot != null ? _tileRoot : (RectTransform)transform;

        public void Build(int columns, int rows)
        {
            if (_views != null && Columns == columns && Rows == rows)
            {
                return;
            }

            Clear();
            Columns = columns;
            Rows = rows;
            FitToFrame();
            _views = new LetterTile[columns, rows];
            for (int c = 0; c < columns; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    LetterTile view = Instantiate(_tilePrefab, TileRoot);
                    view.name = $"Tile_{c}_{r}";
                    view.Rect.sizeDelta = new Vector2(_cellSize, _cellSize);
                    view.SetAnchoredPosition(CellToLocal(new Vector2Int(c, r)));
                    _views[c, r] = view;
                }
            }
        }

        /// <summary>
        /// Bigger boards shrink the whole tile layer so the grid always fits the
        /// frame; tiles keep their designed proportions.
        /// </summary>
        private void FitToFrame()
        {
            var frame = (RectTransform)transform;
            float available = Mathf.Min(frame.rect.width, frame.rect.height) - 2f * _margin;
            float needed = Mathf.Max(Columns, Rows) * Pitch - _spacing;
            float scale = available > 0f && needed > available ? available / needed : 1f;
            TileRoot.localScale = new Vector3(scale, scale, 1f);
        }

        private void Clear()
        {
            if (_views == null)
            {
                return;
            }

            foreach (LetterTile view in _views)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }

            _views = null;
        }

        public LetterTile GetView(Vector2Int cell)
        {
            return _views[cell.x, cell.y];
        }

        public void SetView(Vector2Int cell, LetterTile view)
        {
            _views[cell.x, cell.y] = view;
        }

        public Vector2 CellToLocal(Vector2Int cell)
        {
            return CellToLocal(cell.x, cell.y);
        }

        public Vector2 CellToLocal(int column, float row)
        {
            return new Vector2((column - (Columns - 1) * 0.5f) * Pitch, (row - (Rows - 1) * 0.5f) * Pitch);
        }

        /// <summary>
        /// Finds the cell under a screen point. <paramref name="radius"/> is in
        /// cells: 0.5 accepts the whole square, smaller values only the centre,
        /// which makes diagonal drags reliable.
        /// </summary>
        public bool TryGetCell(Vector2 screenPoint, float radius, out Vector2Int cell)
        {
            cell = default;
            if (_views == null)
            {
                return false;
            }

            if (_canvas == null)
            {
                _canvas = GetComponentInParent<Canvas>();
            }

            Camera camera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay ? _canvas.worldCamera : null;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(TileRoot, screenPoint, camera, out Vector2 local))
            {
                return false;
            }

            float fx = local.x / Pitch + (Columns - 1) * 0.5f;
            float fy = local.y / Pitch + (Rows - 1) * 0.5f;
            int cx = Mathf.RoundToInt(fx);
            int cy = Mathf.RoundToInt(fy);
            if (cx < 0 || cy < 0 || cx >= Columns || cy >= Rows)
            {
                return false;
            }

            float dx = fx - cx;
            float dy = fy - cy;
            bool inside = radius >= 0.5f ? Mathf.Abs(dx) <= 0.5f && Mathf.Abs(dy) <= 0.5f : dx * dx + dy * dy <= radius * radius;
            if (!inside)
            {
                return false;
            }

            cell = new Vector2Int(cx, cy);
            return true;
        }

        /// <summary>World position of a cell centre, for effects.</summary>
        public Vector3 CellWorldPosition(Vector2Int cell)
        {
            return TileRoot.TransformPoint(CellToLocal(cell));
        }
    }
}

using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Lexoria.Puzzle
{
    public enum SelectionChange
    {
        None,
        Added,
        Removed
    }

    /// <summary>
    /// The chain of cells being dragged. Each new cell must touch the previous
    /// one (8 directions) and can only be used once; dragging back onto the
    /// previous cell undoes the last letter.
    /// </summary>
    public sealed class WordSelection
    {
        private readonly List<Vector2Int> _cells = new List<Vector2Int>();
        private readonly List<BoardTile> _tiles = new List<BoardTile>();
        private readonly StringBuilder _builder = new StringBuilder();

        public IReadOnlyList<Vector2Int> Cells => _cells;
        public IReadOnlyList<BoardTile> Tiles => _tiles;
        public int Count => _cells.Count;
        public bool IsEmpty => _cells.Count == 0;
        public Vector2Int Last => _cells[_cells.Count - 1];

        public int LetterCount
        {
            get
            {
                int count = 0;
                foreach (BoardTile tile in _tiles)
                {
                    count += tile.Data.LetterCount;
                }

                return count;
            }
        }

        public bool Contains(Vector2Int cell)
        {
            return _cells.Contains(cell);
        }

        public void Begin(Vector2Int cell, BoardTile tile)
        {
            Clear();
            _cells.Add(cell);
            _tiles.Add(tile);
        }

        /// <summary>Extends or shortens the chain toward <paramref name="cell"/>.</summary>
        public SelectionChange TryStep(Vector2Int cell, BoardTile tile)
        {
            if (_cells.Count == 0 || tile == null || cell == Last)
            {
                return SelectionChange.None;
            }

            if (_cells.Count >= 2 && cell == _cells[_cells.Count - 2])
            {
                _cells.RemoveAt(_cells.Count - 1);
                _tiles.RemoveAt(_tiles.Count - 1);
                return SelectionChange.Removed;
            }

            if (_cells.Contains(cell) || !BoardModel.AreAdjacent(Last, cell))
            {
                return SelectionChange.None;
            }

            _cells.Add(cell);
            _tiles.Add(tile);
            return SelectionChange.Added;
        }

        public void Clear()
        {
            _cells.Clear();
            _tiles.Clear();
        }

        /// <summary>The spelled word in lower case ("qu" for the Qu tile).</summary>
        public string Word
        {
            get
            {
                _builder.Length = 0;
                foreach (BoardTile tile in _tiles)
                {
                    _builder.Append(tile.Data.Letter.ToLowerInvariant());
                }

                return _builder.ToString();
            }
        }
    }
}

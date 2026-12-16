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
    /// Letters picked for the next word, in spelling order. Any tile on the
    /// board can be picked in any order (Bookworm Adventures style); a tile
    /// can only be used once, and picking it again takes it back out.
    /// </summary>
    public sealed class WordSelection
    {
        public const int MaxTiles = 16;

        private readonly List<Vector2Int> _cells = new List<Vector2Int>();
        private readonly List<BoardTile> _tiles = new List<BoardTile>();
        private readonly StringBuilder _builder = new StringBuilder();

        public IReadOnlyList<Vector2Int> Cells => _cells;
        public IReadOnlyList<BoardTile> Tiles => _tiles;
        public int Count => _cells.Count;
        public bool IsEmpty => _cells.Count == 0;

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

        /// <summary>Adds the tile at the end of the word, or removes it if it is already in the word.</summary>
        public SelectionChange Toggle(Vector2Int cell, BoardTile tile)
        {
            int index = _cells.IndexOf(cell);
            if (index >= 0)
            {
                RemoveAt(index);
                return SelectionChange.Removed;
            }

            if (tile == null || _cells.Count >= MaxTiles)
            {
                return SelectionChange.None;
            }

            _cells.Add(cell);
            _tiles.Add(tile);
            return SelectionChange.Added;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _cells.Count)
            {
                return;
            }

            _cells.RemoveAt(index);
            _tiles.RemoveAt(index);
        }

        public void RemoveLast()
        {
            RemoveAt(_cells.Count - 1);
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

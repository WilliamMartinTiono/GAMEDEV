using System;
using System.Collections.Generic;
using Lexoria.Utilities;
using UnityEngine;

namespace Lexoria.Puzzle
{
    public enum TileModifier
    {
        None = 0,

        /// <summary>Gem from 5-letter words or Wild Roar: +25% damage.</summary>
        Amber = 1,

        /// <summary>Enemy Ink Blot: -25% damage.</summary>
        Cursed = 2,

        /// <summary>Locked by an enemy: cannot be used until it thaws.</summary>
        Locked = 3,

        /// <summary>Gem from 6-letter words: heals when used.</summary>
        Emerald = 4,

        /// <summary>Gem from 7+ letter words: +50% damage.</summary>
        Ruby = 5
    }

    /// <summary>A letter on the board. Ids are unique per board for view mapping.</summary>
    public sealed class BoardTile
    {
        public BoardTile(int id, TileData data)
        {
            Id = id;
            Data = data;
        }

        public int Id { get; }
        public TileData Data { get; set; }
        public TileModifier Modifier { get; set; }

        /// <summary>Enemy turns left before a Locked tile opens again.</summary>
        public int LockTurns { get; set; }

        public bool IsLocked => Modifier == TileModifier.Locked;
        public bool IsGem => Modifier == TileModifier.Amber || Modifier == TileModifier.Emerald || Modifier == TileModifier.Ruby;
    }

    /// <summary>A tile that fell from one cell to another during gravity.</summary>
    public struct TileMove
    {
        public BoardTile Tile;
        public Vector2Int From;
        public Vector2Int To;
    }

    /// <summary>A new tile dropped in from above the board.</summary>
    public struct TileSpawn
    {
        public BoardTile Tile;
        public Vector2Int To;

        /// <summary>Row above the board it starts from (rows, rows + 1, ...).</summary>
        public int StartRow;
    }

    /// <summary>
    /// Weighted letter picker. Draw weights come from TileData; every draw is
    /// O(log n) over a cumulative table.
    /// </summary>
    public sealed class LetterBag
    {
        private readonly List<TileData> _all = new List<TileData>();
        private readonly List<TileData> _vowels = new List<TileData>();
        private readonly List<int> _allCumulative = new List<int>();
        private readonly List<int> _vowelCumulative = new List<int>();

        public LetterBag(IEnumerable<TileData> tiles)
        {
            foreach (TileData tile in tiles)
            {
                if (tile == null || tile.Weight <= 0)
                {
                    continue;
                }

                Append(_all, _allCumulative, tile);
                if (tile.IsVowel)
                {
                    Append(_vowels, _vowelCumulative, tile);
                }
            }

            if (_all.Count == 0)
            {
                throw new InvalidOperationException("LetterBag needs at least one tile with a positive weight.");
            }

            if (_vowels.Count == 0)
            {
                throw new InvalidOperationException("LetterBag needs at least one vowel tile.");
            }
        }

        private static void Append(List<TileData> list, List<int> cumulative, TileData tile)
        {
            int previous = cumulative.Count > 0 ? cumulative[cumulative.Count - 1] : 0;
            list.Add(tile);
            cumulative.Add(previous + tile.Weight);
        }

        public TileData Pick(SeededRandom random)
        {
            return PickFrom(_all, _allCumulative, random);
        }

        public TileData PickVowel(SeededRandom random)
        {
            return PickFrom(_vowels, _vowelCumulative, random);
        }

        private static TileData PickFrom(List<TileData> list, List<int> cumulative, SeededRandom random)
        {
            int roll = random.NextInt(0, cumulative[cumulative.Count - 1]);
            int low = 0;
            int high = cumulative.Count - 1;
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (roll < cumulative[mid])
                {
                    high = mid;
                }
                else
                {
                    low = mid + 1;
                }
            }

            return list[low];
        }
    }

    /// <summary>
    /// The letter grid (4x4 in battle). Row 0 is the bottom row. Holds no Unity objects,
    /// so every rule here is testable without a scene.
    /// </summary>
    public sealed class BoardModel
    {
        private readonly BoardTile[,] _cells;
        private readonly LetterBag _bag;
        private readonly SeededRandom _random;
        private int _nextId = 1;

        public BoardModel(int columns, int rows, LetterBag bag, SeededRandom random, int minimumVowels)
        {
            Columns = columns;
            Rows = rows;
            _bag = bag;
            _random = random;
            MinimumVowels = Mathf.Clamp(minimumVowels, 0, columns * rows);
            _cells = new BoardTile[columns, rows];
        }

        public int Columns { get; }
        public int Rows { get; }
        public int MinimumVowels { get; }

        public BoardTile this[int column, int row] => _cells[column, row];

        public BoardTile Get(Vector2Int cell)
        {
            return InBounds(cell) ? _cells[cell.x, cell.y] : null;
        }

        public bool InBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x < Columns && cell.y < Rows;
        }

        public int CountVowels()
        {
            int count = 0;
            foreach (BoardTile tile in _cells)
            {
                if (tile != null && tile.Data.IsVowel)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Fills every cell with fresh random letters.</summary>
        public void Fill(int extraVowels = 0)
        {
            var created = new List<BoardTile>(Columns * Rows);
            for (int c = 0; c < Columns; c++)
            {
                for (int r = 0; r < Rows; r++)
                {
                    BoardTile tile = CreateTile(_bag.Pick(_random));
                    _cells[c, r] = tile;
                    created.Add(tile);
                }
            }

            EnforceVowels(created, Mathf.Min(Columns * Rows, MinimumVowels + Mathf.Max(0, extraVowels)));
        }

        /// <summary>
        /// Removes the given cells, drops the tiles above them and fills the gaps
        /// from the top. Only new tiles are changed to keep the vowel minimum.
        /// </summary>
        public void Collapse(IReadOnlyCollection<Vector2Int> removed, List<TileMove> moves, List<TileSpawn> spawns)
        {
            moves.Clear();
            spawns.Clear();
            foreach (Vector2Int cell in removed)
            {
                if (InBounds(cell))
                {
                    _cells[cell.x, cell.y] = null;
                }
            }

            var created = new List<BoardTile>();
            for (int c = 0; c < Columns; c++)
            {
                int write = 0;
                for (int r = 0; r < Rows; r++)
                {
                    BoardTile tile = _cells[c, r];
                    if (tile == null)
                    {
                        continue;
                    }

                    if (r != write)
                    {
                        _cells[c, write] = tile;
                        _cells[c, r] = null;
                        moves.Add(new TileMove { Tile = tile, From = new Vector2Int(c, r), To = new Vector2Int(c, write) });
                    }

                    write++;
                }

                int firstEmpty = write;
                for (int r = write; r < Rows; r++)
                {
                    BoardTile tile = CreateTile(_bag.Pick(_random));
                    _cells[c, r] = tile;
                    created.Add(tile);
                    spawns.Add(new TileSpawn { Tile = tile, To = new Vector2Int(c, r), StartRow = Rows + (r - firstEmpty) });
                }
            }

            EnforceVowels(created, MinimumVowels);
        }

        /// <summary>Changes the letters of random tiles in <paramref name="candidates"/> until the board has enough vowels.</summary>
        private void EnforceVowels(List<BoardTile> candidates, int minimum)
        {
            int vowels = CountVowels();
            if (vowels >= minimum)
            {
                return;
            }

            var consonants = new List<BoardTile>();
            foreach (BoardTile tile in candidates)
            {
                if (!tile.Data.IsVowel)
                {
                    consonants.Add(tile);
                }
            }

            _random.Shuffle(consonants);
            for (int i = 0; i < consonants.Count && vowels < minimum; i++)
            {
                consonants[i].Data = _bag.PickVowel(_random);
                vowels++;
            }
        }

        /// <summary>
        /// Gives up to <paramref name="max"/> of the plain consonant tiles in <paramref name="candidates"/>
        /// the letters in <paramref name="wanted"/> (in order). Consonants are used so the vowel minimum holds.
        /// </summary>
        public List<BoardTile> SeedLetters(IList<BoardTile> candidates, IList<TileData> wanted, int max)
        {
            var changed = new List<BoardTile>();
            if (candidates == null || wanted == null)
            {
                return changed;
            }

            var pool = new List<BoardTile>();
            foreach (BoardTile tile in candidates)
            {
                if (tile != null && tile.Modifier == TileModifier.None && !tile.Data.IsVowel)
                {
                    pool.Add(tile);
                }
            }

            _random.Shuffle(pool);
            for (int i = 0; i < wanted.Count && changed.Count < max && changed.Count < pool.Count; i++)
            {
                if (wanted[i] == null)
                {
                    continue;
                }

                BoardTile tile = pool[changed.Count];
                tile.Data = wanted[i];
                changed.Add(tile);
            }

            return changed;
        }

        /// <summary>Puts <paramref name="modifier"/> on up to <paramref name="count"/> random plain tiles.</summary>
        public List<BoardTile> ApplyModifierToRandom(TileModifier modifier, int count)
        {
            var plain = new List<BoardTile>();
            foreach (BoardTile tile in _cells)
            {
                if (tile != null && tile.Modifier == TileModifier.None)
                {
                    plain.Add(tile);
                }
            }

            _random.Shuffle(plain);
            int take = Mathf.Min(count, plain.Count);
            plain.RemoveRange(take, plain.Count - take);
            foreach (BoardTile tile in plain)
            {
                tile.Modifier = modifier;
            }

            return plain;
        }

        public int ClearModifier(TileModifier modifier)
        {
            int cleared = 0;
            foreach (BoardTile tile in _cells)
            {
                if (tile != null && tile.Modifier == modifier)
                {
                    tile.Modifier = TileModifier.None;
                    cleared++;
                }
            }

            return cleared;
        }

        /// <summary>Counts down every lock; returns the tiles that opened this turn.</summary>
        public List<BoardTile> TickLocks()
        {
            var opened = new List<BoardTile>();
            foreach (BoardTile tile in _cells)
            {
                if (tile != null && tile.IsLocked && --tile.LockTurns <= 0)
                {
                    tile.Modifier = TileModifier.None;
                    tile.LockTurns = 0;
                    opened.Add(tile);
                }
            }

            return opened;
        }

        public Vector2Int FindCell(BoardTile tile)
        {
            for (int c = 0; c < Columns; c++)
            {
                for (int r = 0; r < Rows; r++)
                {
                    if (_cells[c, r] == tile)
                    {
                        return new Vector2Int(c, r);
                    }
                }
            }

            return new Vector2Int(-1, -1);
        }

        private BoardTile CreateTile(TileData data)
        {
            return new BoardTile(_nextId++, data);
        }

        public static bool AreAdjacent(Vector2Int a, Vector2Int b)
        {
            int dx = Mathf.Abs(a.x - b.x);
            int dy = Mathf.Abs(a.y - b.y);
            return (dx != 0 || dy != 0) && dx <= 1 && dy <= 1;
        }
    }
}

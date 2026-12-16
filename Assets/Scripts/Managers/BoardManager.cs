using System;
using System.Collections;
using System.Collections.Generic;
using Lexoria.Battle;
using Lexoria.Puzzle;
using Lexoria.Utilities;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>A released selection, already checked against the dictionary.</summary>
    public sealed class WordSubmission
    {
        public string Word;
        public bool IsValid;
        public int LetterCount;
        public readonly List<Vector2Int> Cells = new List<Vector2Int>();
        public readonly List<BoardTile> Tiles = new List<BoardTile>();

        public WordCast ToCast(WordCategory category)
        {
            var cast = new WordCast
            {
                Word = Word,
                LetterCount = LetterCount,
                Category = category
            };

            foreach (BoardTile tile in Tiles)
            {
                cast.LetterSum += tile.Data.Value;
                cast.HasHardLetter |= tile.Data.IsHardLetter;
                if (tile.Modifier == TileModifier.Amber)
                {
                    cast.AmberCount++;
                }
                else if (tile.Modifier == TileModifier.Cursed)
                {
                    cast.CursedCount++;
                }
            }

            return cast;
        }
    }

    /// <summary>
    /// Runs the letter board: generation, drag selection (8 directions, no
    /// reuse, drag back to undo), live word feedback, dictionary check on
    /// release, and the remove - gravity - refill sequence.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BoardManager : ManagerBase<BoardManager>
    {
        public static readonly Color SelectValid = new Color(0.16f, 0.62f, 0.56f, 1f);
        public static readonly Color SelectPending = new Color(0.96f, 0.80f, 0.35f, 1f);
        public static readonly Color SelectInvalid = new Color(0.69f, 0.23f, 0.18f, 1f);

        [SerializeField] private PuzzleBoard _board;

        [Min(4)]
        [SerializeField] private int _columns = 8;

        [Min(4)]
        [SerializeField] private int _rows = 8;

        [Range(0f, 0.6f)]
        [SerializeField] private float _minimumVowelShare = 0.25f;

        [Tooltip("Hit radius in cells while dragging. Below 0.5 makes diagonals easier.")]
        [Range(0.3f, 0.5f)]
        [SerializeField] private float _dragHitRadius = 0.4f;

        private readonly WordSelection _selection = new WordSelection();
        private readonly List<TileMove> _moves = new List<TileMove>();
        private readonly List<TileSpawn> _spawns = new List<TileSpawn>();

        private BoardModel _model;
        private ChapterData _chapter;
        private SeededRandom _random;
        private bool _dragging;

        public PuzzleBoard Board => _board;
        public BoardModel Model => _model;
        public WordSelection Selection => _selection;
        public bool InputEnabled { get; set; }
        public bool IsBusy { get; private set; }

        /// <summary>Raised on every change while dragging (word in lower case, may be empty).</summary>
        public event Action<WordSelection> SelectionChanged;

        /// <summary>Raised when the player releases a selection of at least one tile.</summary>
        public event Action<WordSubmission> WordSubmitted;

        public void Initialize(ChapterData chapter, IReadOnlyList<TileData> tiles, int seed)
        {
            _chapter = chapter;
            _random = seed != 0 ? new SeededRandom(seed) : SeededRandom.FromTime();
            int minimumVowels = Mathf.CeilToInt(_columns * _rows * _minimumVowelShare);
            _model = new BoardModel(_columns, _rows, new LetterBag(tiles), _random, minimumVowels);
            _model.Fill();
            _board.Build(_columns, _rows);
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    var cell = new Vector2Int(c, r);
                    LetterTile view = _board.GetView(cell);
                    view.Bind(_model[c, r], SpriteFor(_model[c, r]));
                    view.SetAnchoredPosition(_board.CellToLocal(cell));
                }
            }
        }

        public IEnumerator PlayIntro()
        {
            IsBusy = true;
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    var cell = new Vector2Int(c, r);
                    LetterTile view = _board.GetView(cell);
                    view.SetAnchoredPosition(_board.CellToLocal(c, r + _rows));
                    view.MoveTo(_board.CellToLocal(cell), 0.35f, c * 0.03f + r * 0.015f);
                }
            }

            yield return new WaitForSeconds(0.35f + _columns * 0.03f + _rows * 0.015f);
            IsBusy = false;
        }

        private Sprite SpriteFor(BoardTile tile)
        {
            return _chapter != null ? _chapter.GetLetterSprite(tile.Data.SpriteIndex) : null;
        }

        // ---------------- Input ----------------

        private void Update()
        {
            if (_model == null || IsBusy)
            {
                return;
            }

            InputManager input = InputManager.Instance;
            if (input == null)
            {
                return;
            }

            if (!InputEnabled)
            {
                if (_dragging)
                {
                    CancelSelection();
                }

                return;
            }

            if (!_dragging)
            {
                if (input.PointerDown && _board.TryGetCell(input.PointerPosition, 0.5f, out Vector2Int start))
                {
                    _dragging = true;
                    _selection.Begin(start, _model.Get(start));
                    OnSelectionChanged(true);
                }

                return;
            }

            if (input.PointerHeld)
            {
                if (_board.TryGetCell(input.PointerPosition, _dragHitRadius, out Vector2Int cell))
                {
                    SelectionChange change = _selection.TryStep(cell, _model.Get(cell));
                    if (change != SelectionChange.None)
                    {
                        OnSelectionChanged(change == SelectionChange.Added);
                    }
                }

                return;
            }

            // Released (or focus lost while dragging).
            _dragging = false;
            Submit();
        }

        private void OnSelectionChanged(bool added)
        {
            string word = _selection.Word;
            bool valid = IsWordValid(word, _selection.LetterCount);
            Color color = valid ? SelectValid : SelectPending;
            RefreshHighlights(color);
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(added ? SfxId.Select : SfxId.Deselect, 1f + 0.05f * _selection.Count);
            }

            SelectionChanged?.Invoke(_selection);
        }

        private void RefreshHighlights(Color color)
        {
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    var cell = new Vector2Int(c, r);
                    _board.GetView(cell).SetSelected(_selection.Contains(cell), color);
                }
            }
        }

        public bool IsWordValid(string word, int letterCount)
        {
            return letterCount >= DictionaryManager.MinimumWordLength && DictionaryManager.Exists && DictionaryManager.Instance.IsValid(word);
        }

        private void Submit()
        {
            if (_selection.IsEmpty)
            {
                return;
            }

            if (_selection.LetterCount < DictionaryManager.MinimumWordLength)
            {
                // Taps and 1-2 letter drags are not word attempts: drop them without costing the turn.
                CancelSelection();
                return;
            }

            var submission = new WordSubmission
            {
                Word = _selection.Word,
                LetterCount = _selection.LetterCount
            };
            submission.Cells.AddRange(_selection.Cells);
            submission.Tiles.AddRange(_selection.Tiles);
            submission.IsValid = IsWordValid(submission.Word, submission.LetterCount);
            WordSubmitted?.Invoke(submission);
        }

        public void CancelSelection()
        {
            _dragging = false;
            _selection.Clear();
            RefreshHighlights(Color.clear);
            SelectionChanged?.Invoke(_selection);
        }

        /// <summary>Invalid word: flash red, shake, clear.</summary>
        public IEnumerator RejectSelection()
        {
            IsBusy = true;
            RefreshHighlights(SelectInvalid);
            foreach (Vector2Int cell in _selection.Cells)
            {
                _board.GetView(cell).PlayShake();
            }

            yield return new WaitForSeconds(0.3f);
            CancelSelection();
            IsBusy = false;
        }

        // ---------------- Board changes ----------------

        /// <summary>Removes the used tiles, drops the rest and refills from the top.</summary>
        public IEnumerator ConsumeSelection(WordSubmission submission)
        {
            IsBusy = true;
            _selection.Clear();
            RefreshHighlights(Color.clear);
            SelectionChanged?.Invoke(_selection);

            var removedViews = new List<LetterTile>();
            foreach (Vector2Int cell in submission.Cells)
            {
                LetterTile view = _board.GetView(cell);
                removedViews.Add(view);
                StartCoroutine(view.PlayRemove());
            }

            yield return new WaitForSeconds(0.18f);

            var viewsByTile = new Dictionary<int, LetterTile>();
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    LetterTile view = _board.GetView(new Vector2Int(c, r));
                    if (view.Tile != null && !removedViews.Contains(view))
                    {
                        viewsByTile[view.Tile.Id] = view;
                    }
                }
            }

            _model.Collapse(submission.Cells, _moves, _spawns);
            var spawnStart = new Dictionary<int, int>();
            foreach (TileSpawn spawn in _spawns)
            {
                spawnStart[spawn.Tile.Id] = spawn.StartRow;
            }

            int free = 0;
            float longest = 0f;
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    var cell = new Vector2Int(c, r);
                    BoardTile tile = _model[c, r];
                    Vector2 target = _board.CellToLocal(cell);
                    if (viewsByTile.TryGetValue(tile.Id, out LetterTile existing))
                    {
                        _board.SetView(cell, existing);
                        float distance = Vector2.Distance(existing.Rect.anchoredPosition, target) / _board.Pitch;
                        if (distance > 0.01f)
                        {
                            float duration = 0.16f + 0.05f * distance;
                            existing.MoveTo(target, duration, 0f);
                            longest = Mathf.Max(longest, duration);
                        }
                    }
                    else
                    {
                        LetterTile view = removedViews[free++];
                        _board.SetView(cell, view);
                        view.Bind(tile, SpriteFor(tile));
                        int startRow = spawnStart.TryGetValue(tile.Id, out int row) ? row : _rows;
                        view.SetAnchoredPosition(_board.CellToLocal(c, startRow));
                        float distance = startRow - r;
                        float duration = 0.16f + 0.05f * distance;
                        float delay = 0.04f * (startRow - _rows);
                        view.MoveTo(target, duration, delay);
                        longest = Mathf.Max(longest, duration + delay);
                    }
                }
            }

            yield return new WaitForSeconds(longest + 0.05f);
            IsBusy = false;
        }

        /// <summary>Shift Compass: redraws every letter with extra vowels.</summary>
        public IEnumerator Reroll(int extraVowels)
        {
            IsBusy = true;
            CancelSelection();
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    StartCoroutine(_board.GetView(new Vector2Int(c, r)).PlayRemove());
                }
            }

            yield return new WaitForSeconds(0.2f);
            _model.Fill(extraVowels);
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    var cell = new Vector2Int(c, r);
                    LetterTile view = _board.GetView(cell);
                    view.Bind(_model[c, r], SpriteFor(_model[c, r]));
                    view.SetAnchoredPosition(_board.CellToLocal(cell));
                    view.PlayPop();
                }
            }

            yield return new WaitForSeconds(0.3f);
            IsBusy = false;
        }

        /// <summary>Marks random tiles (Amber from Wild Roar, Cursed from enemy Ink Blots).</summary>
        public List<BoardTile> ApplyModifier(TileModifier modifier, int count)
        {
            List<BoardTile> changed = _model.ApplyModifierToRandom(modifier, count);
            foreach (BoardTile tile in changed)
            {
                Vector2Int cell = _model.FindCell(tile);
                LetterTile view = _board.GetView(cell);
                view.RefreshModifier();
                view.PlayPop();
            }

            return changed;
        }

        /// <summary>Prism Cleanse: removes every curse. Returns how many tiles were cleansed.</summary>
        public int Cleanse()
        {
            int cleared = _model.ClearModifier(TileModifier.Cursed);
            if (cleared > 0)
            {
                for (int c = 0; c < _columns; c++)
                {
                    for (int r = 0; r < _rows; r++)
                    {
                        LetterTile view = _board.GetView(new Vector2Int(c, r));
                        view.RefreshModifier();
                    }
                }
            }

            return cleared;
        }

        public Vector3 SelectionCenterWorld(IReadOnlyList<Vector2Int> cells)
        {
            if (cells == null || cells.Count == 0)
            {
                return _board.TileRoot.position;
            }

            Vector3 sum = Vector3.zero;
            foreach (Vector2Int cell in cells)
            {
                sum += _board.CellWorldPosition(cell);
            }

            return sum / cells.Count;
        }
    }
}

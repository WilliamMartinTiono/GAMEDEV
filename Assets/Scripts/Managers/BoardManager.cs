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
                else if (tile.Modifier == TileModifier.Ruby)
                {
                    cast.RubyCount++;
                }
                else if (tile.Modifier == TileModifier.Emerald)
                {
                    cast.EmeraldCount++;
                }
            }

            return cast;
        }
    }

    /// <summary>
    /// Runs the letter board (Bookworm Adventures style): generation, tap, drag
    /// across or type any letters in any order to build a word (tap again,
    /// slide back or Backspace to take a letter back),
    /// live word feedback, dictionary check, Attack, and the remove - gravity -
    /// refill sequence.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BoardManager : ManagerBase<BoardManager>
    {
        public static readonly Color SelectValid = new Color(0.16f, 0.62f, 0.56f, 1f);
        public static readonly Color SelectPending = new Color(0.96f, 0.80f, 0.35f, 1f);
        public static readonly Color SelectInvalid = new Color(0.69f, 0.23f, 0.18f, 1f);

        [SerializeField] private PuzzleBoard _board;

        [Min(3)]
        [SerializeField] private int _columns = 4;

        [Min(3)]
        [SerializeField] private int _rows = 4;

        [Range(0f, 0.6f)]
        [SerializeField] private float _minimumVowelShare = 0.25f;

        private readonly WordSelection _selection = new WordSelection();
        private readonly List<TileMove> _moves = new List<TileMove>();
        private readonly List<TileSpawn> _spawns = new List<TileSpawn>();
        private readonly List<char> _typed = new List<char>();
        private bool _quTyped;

        private BoardModel _model;
        private ChapterData _chapter;
        private SeededRandom _random;

        public PuzzleBoard Board => _board;
        public BoardModel Model => _model;
        public WordSelection Selection => _selection;
        public bool InputEnabled { get; set; }
        public bool IsBusy { get; private set; }

        /// <summary>Raised whenever a letter is added to or removed from the word (may be empty).</summary>
        public event Action<WordSelection> SelectionChanged;

        /// <summary>Raised when the player attacks with the current word.</summary>
        public event Action<WordSubmission> WordSubmitted;

        private readonly Dictionary<string, TileData> _tilesByLetter = new Dictionary<string, TileData>();

        /// <summary>
        /// A word the board quietly helps with (the battle's secret word): missing letters of it
        /// are favoured when new tiles fall. Set before <see cref="Initialize"/>; null for none.
        /// </summary>
        public string WantedWord { get; set; }

        public void Initialize(ChapterData chapter, IReadOnlyList<TileData> tiles, int seed)
        {
            _chapter = chapter;
            if (chapter != null)
            {
                _columns = chapter.BoardSize;
                _rows = chapter.BoardSize;
            }

            _random = seed != 0 ? new SeededRandom(seed) : SeededRandom.FromTime();
            int minimumVowels = Mathf.CeilToInt(_columns * _rows * _minimumVowelShare);
            _model = new BoardModel(_columns, _rows, new LetterBag(tiles), _random, minimumVowels);
            _tilesByLetter.Clear();
            foreach (TileData tile in tiles)
            {
                if (tile != null && !string.IsNullOrEmpty(tile.Letter))
                {
                    _tilesByLetter[tile.Letter.ToLowerInvariant()] = tile;
                }
            }

            _model.Fill();
            SeedWanted(AllTiles(), 2);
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

        private Vector2Int _hoverCell = new Vector2Int(-1, -1);

        private void UpdateHover(InputManager input)
        {
            Vector2Int cell = new Vector2Int(-1, -1);
            if (input != null && !IsBusy && InputEnabled && _board.TryGetCell(input.PointerPosition, 0.5f, out Vector2Int hovered))
            {
                cell = hovered;
            }

            if (cell == _hoverCell)
            {
                return;
            }

            if (_hoverCell.x >= 0 && _hoverCell.x < _columns && _hoverCell.y >= 0 && _hoverCell.y < _rows)
            {
                _board.GetView(_hoverCell).SetHover(false);
            }

            _hoverCell = cell;
            if (cell.x >= 0)
            {
                _board.GetView(cell).SetHover(true);
            }
        }

        private void Update()
        {
            if (_model == null)
            {
                return;
            }

            InputManager input = InputManager.Instance;
            UpdateHover(input);
            if (IsBusy || !InputEnabled || input == null)
            {
                _pressActive = false;
                return;
            }

            UpdatePointer(input);

            _typed.Clear();
            input.ReadTypedLetters(_typed);
            foreach (char letter in _typed)
            {
                TypeLetter(letter);
            }

            if (input.BackspacePressed && !_selection.IsEmpty)
            {
                _quTyped = false;
                _selection.RemoveLast();
                OnSelectionChanged(false);
            }

            if (input.ClearPressed && !_selection.IsEmpty)
            {
                PlaySfx(SfxId.Deselect, 0.9f);
                CancelSelection();
            }
        }

        // Pointer state: a press can be a tap (toggle one letter) or the start of a drag.
        private bool _pressActive;
        private bool _pressAdded;
        private bool _dragMoved;
        private Vector2Int _pressCell;
        private Vector2Int _dragCell;

        /// <summary>
        /// Mouse / touch. Tap a letter to add it (tap again to take it back), or
        /// press and drag across letters to add them in the order you pass them;
        /// sliding back onto the previous letter undoes the last one. Releasing a
        /// drag on a valid word attacks straight away.
        /// </summary>
        private void UpdatePointer(InputManager input)
        {
            if (input.PointerDown && _board.TryGetCell(input.PointerPosition, 0.48f, out Vector2Int cell))
            {
                _quTyped = false;
                _pressActive = true;
                _dragMoved = false;
                _pressAdded = false;
                _pressCell = cell;
                _dragCell = cell;
                if (!_selection.Contains(cell))
                {
                    _pressAdded = TryAdd(cell);
                    if (!_pressAdded)
                    {
                        _pressActive = false;
                    }
                }

                return;
            }

            if (!_pressActive)
            {
                return;
            }

            if (input.PointerHeld)
            {
                // A smaller hit circle keeps diagonal drags from catching the neighbours.
                if (_board.TryGetCell(input.PointerPosition, 0.38f, out Vector2Int over) && over != _dragCell)
                {
                    _dragCell = over;
                    _dragMoved = true;
                    int count = _selection.Count;
                    if (count >= 2 && _selection.Cells[count - 2] == over)
                    {
                        _selection.RemoveLast();
                        OnSelectionChanged(false);
                    }
                    else if (!_selection.Contains(over))
                    {
                        TryAdd(over);
                    }
                }

                return;
            }

            // Released.
            _pressActive = false;
            if (!_dragMoved)
            {
                if (!_pressAdded && _selection.Contains(_pressCell))
                {
                    _selection.Toggle(_pressCell, null);
                    OnSelectionChanged(false);
                }

                return;
            }

            if (_selection.LetterCount >= DictionaryManager.MinimumWordLength && IsWordValid(_selection.Word, _selection.LetterCount))
            {
                Submit();
            }
        }

        private bool TryAdd(Vector2Int cell)
        {
            BoardTile tile = _model.Get(cell);
            if (tile == null)
            {
                return false;
            }

            if (tile.IsLocked)
            {
                _board.GetView(cell).PlayShake();
                PlaySfx(SfxId.InvalidWord, 1.3f);
                return false;
            }

            if (_selection.Toggle(cell, tile) != SelectionChange.Added)
            {
                return false;
            }

            OnSelectionChanged(true);
            return true;
        }

        /// <summary>
        /// Keyboard: picks a free tile showing <paramref name="letter"/>. Prefers
        /// Amber tiles, then plain ones, then Cursed ones, reading from the top
        /// left. Typing "u" right after "q" is absorbed by the Qu tile.
        /// </summary>
        public bool TypeLetter(char letter)
        {
            if (IsBusy || !InputEnabled || _model == null)
            {
                return false;
            }

            letter = char.ToLowerInvariant(letter);
            if (_quTyped && letter == 'u')
            {
                _quTyped = false;
                return true;
            }

            _quTyped = false;
            Vector2Int best = default;
            int bestScore = -1;
            for (int r = _rows - 1; r >= 0; r--)
            {
                for (int c = 0; c < _columns; c++)
                {
                    var cell = new Vector2Int(c, r);
                    BoardTile tile = _model[c, r];
                    if (tile == null || tile.IsLocked || _selection.Contains(cell) || string.IsNullOrEmpty(tile.Data.Letter) || char.ToLowerInvariant(tile.Data.Letter[0]) != letter)
                    {
                        continue;
                    }

                    int score = tile.IsGem ? 2 : tile.Modifier == TileModifier.Cursed ? 0 : 1;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = cell;
                    }
                }
            }

            if (bestScore < 0)
            {
                // No free tile with that letter.
                PlaySfx(SfxId.InvalidWord, 1.4f);
                return false;
            }

            BoardTile picked = _model.Get(best);
            if (_selection.Toggle(best, picked) != SelectionChange.Added)
            {
                return false;
            }

            _quTyped = picked.Data.IsQu;
            OnSelectionChanged(true);
            return true;
        }

        private static void PlaySfx(SfxId id, float pitch)
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(id, pitch);
            }
        }

        /// <summary>Takes the letter at <paramref name="index"/> in the word back to the board.</summary>
        public void RemoveFromWord(int index)
        {
            if (IsBusy || !InputEnabled || index < 0 || index >= _selection.Count)
            {
                return;
            }

            _quTyped = false;
            _selection.RemoveAt(index);
            OnSelectionChanged(false);
        }

        /// <summary>True when the current word can be used to attack.</summary>
        public bool CanSubmit => !IsBusy && InputEnabled && IsWordValid(_selection.Word, _selection.LetterCount);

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

        /// <summary>Attack: sends the current word if the dictionary accepts it.</summary>
        public bool Submit()
        {
            if (!CanSubmit)
            {
                return false;
            }

            var submission = new WordSubmission
            {
                Word = _selection.Word,
                LetterCount = _selection.LetterCount,
                IsValid = true
            };
            submission.Cells.AddRange(_selection.Cells);
            submission.Tiles.AddRange(_selection.Tiles);
            WordSubmitted?.Invoke(submission);
            return true;
        }

        public void CancelSelection()
        {
            _quTyped = false;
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
            CreatedGem = null;
            if (_spawns.Count > 0 && _random.NextFloat() < WantedSeedChance)
            {
                var spawned = new List<BoardTile>(_spawns.Count);
                foreach (TileSpawn spawn in _spawns)
                {
                    spawned.Add(spawn.Tile);
                }

                SeedWanted(spawned, 1);
            }

            TileModifier gem = GemForLength(submission.LetterCount);
            if (gem != TileModifier.None && _spawns.Count > 0)
            {
                // Bookworm-style reward: long words leave a gem tile behind.
                BoardTile reward = _spawns[_random.NextInt(0, _spawns.Count)].Tile;
                reward.Modifier = gem;
                CreatedGem = reward;
            }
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

        /// <summary>The gem tile the last word created, or null.</summary>
        public BoardTile CreatedGem { get; private set; }

        public static TileModifier GemForLength(int letters)
        {
            return letters >= 7 ? TileModifier.Ruby : letters == 6 ? TileModifier.Emerald : letters == 5 ? TileModifier.Amber : TileModifier.None;
        }

        public Vector3 TileWorldPosition(BoardTile tile)
        {
            Vector2Int cell = _model.FindCell(tile);
            return cell.x >= 0 ? _board.CellWorldPosition(cell) : _board.TileRoot.position;
        }

        /// <summary>Counts down locks at the end of a round and opens the expired ones.</summary>
        public int TickLocks()
        {
            List<BoardTile> opened = _model.TickLocks();
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    LetterTile view = _board.GetView(new Vector2Int(c, r));
                    view.RefreshModifier();
                    if (opened.Contains(view.Tile))
                    {
                        view.PlayPop();
                    }
                }
            }

            return opened.Count;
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
            SeedWanted(AllTiles(), 2);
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
        public List<BoardTile> ApplyModifier(TileModifier modifier, int count, int lockTurns = 2)
        {
            List<BoardTile> changed = _model.ApplyModifierToRandom(modifier, count);
            foreach (BoardTile tile in changed)
            {
                tile.LockTurns = modifier == TileModifier.Locked ? Mathf.Max(1, lockTurns) : 0;
                Vector2Int cell = _model.FindCell(tile);
                LetterTile view = _board.GetView(cell);
                view.RefreshModifier();
                view.PlayPop();
            }

            return changed;
        }

        private const float WantedSeedChance = 0.6f;

        private List<BoardTile> AllTiles()
        {
            var all = new List<BoardTile>(_columns * _rows);
            for (int c = 0; c < _columns; c++)
            {
                for (int r = 0; r < _rows; r++)
                {
                    all.Add(_model[c, r]);
                }
            }

            return all;
        }

        /// <summary>Letters of <see cref="WantedWord"/> the board has fewer of than the word needs.</summary>
        private List<TileData> MissingWanted()
        {
            var missing = new List<TileData>();
            if (string.IsNullOrEmpty(WantedWord) || _model == null)
            {
                return missing;
            }

            var onBoard = new Dictionary<string, int>();
            foreach (BoardTile tile in AllTiles())
            {
                if (tile != null && !tile.IsLocked)
                {
                    string letter = tile.Data.Letter.ToLowerInvariant();
                    onBoard[letter] = onBoard.TryGetValue(letter, out int n) ? n + 1 : 1;
                }
            }

            foreach (char c in WantedWord)
            {
                string letter = c.ToString();
                if (onBoard.TryGetValue(letter, out int have) && have > 0)
                {
                    onBoard[letter] = have - 1;
                }
                else if (_tilesByLetter.TryGetValue(letter, out TileData data))
                {
                    missing.Add(data);
                }
            }

            _random.Shuffle(missing);
            return missing;
        }

        private void SeedWanted(IList<BoardTile> candidates, int max)
        {
            List<TileData> missing = MissingWanted();
            if (missing.Count > 0)
            {
                _model.SeedLetters(candidates, missing, max);
            }
        }

        /// <summary>Word Erasure: up to <paramref name="count"/> plain consonants turn into hard letters (J, K, X, Z...).</summary>
        public int EraseLetters(int count)
        {
            var hard = new List<TileData>();
            foreach (TileData data in _tilesByLetter.Values)
            {
                if (data.IsHardLetter && !data.IsQu)
                {
                    hard.Add(data);
                }
            }

            if (hard.Count == 0 || _model == null)
            {
                return 0;
            }

            var wanted = new List<TileData>(count);
            for (int i = 0; i < count; i++)
            {
                wanted.Add(hard[_random.NextInt(0, hard.Count)]);
            }

            List<BoardTile> changed = _model.SeedLetters(AllTiles(), wanted, count);
            foreach (BoardTile tile in changed)
            {
                LetterTile view = _board.GetView(_model.FindCell(tile));
                view.Bind(tile, SpriteFor(tile));
                view.PlayPop();
            }

            return changed.Count;
        }

        public int TileCount => _columns * _rows;

        /// <summary>Prism Cleanse: removes every curse and lock. Returns how many tiles were cleansed.</summary>
        public int Cleanse()
        {
            int cleared = _model.ClearModifier(TileModifier.Cursed) + _model.ClearModifier(TileModifier.Locked);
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

using System.Collections;
using System.Collections.Generic;
using Lexoria.Battle;
using Lexoria.Characters;
using Lexoria.Puzzle;
using Lexoria.Story;
using Lexoria.UI;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lexoria.Managers
{
    /// <summary>
    /// Runs one battle: hero vs. enemy, word resolution, enemy AI turns,
    /// statuses, companion skills, Guardian bonuses, victory and defeat.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BattleManager : ManagerBase<BattleManager>
    {
        private static readonly Color PoisonColor = new Color(0.6f, 0.9f, 0.3f, 1f);
        private static readonly Color CurseColor = new Color(0.62f, 0.42f, 0.78f, 1f);
        private static readonly Color ShieldColor = new Color(0.55f, 0.8f, 1f, 1f);

        [Header("Scene")]
        [SerializeField] private Image _background;
        [SerializeField] private CharacterView _heroView;
        [SerializeField] private CharacterView _guardianView;
        [SerializeField] private CharacterView _enemyView;
        [SerializeField] private CharacterView _bossView;

        [Header("UI")]
        [SerializeField] private HPBar _heroHp;
        [SerializeField] private HPBar _enemyHp;
        [SerializeField] private WordDisplay _wordDisplay;
        [SerializeField] private WordTray _wordTray;
        [SerializeField] private Button _attackButton;
        [SerializeField] private Button _scrambleButton;
        [SerializeField] private Button _clearButton;
        [SerializeField] private BattleHUD _hud;
        [SerializeField] private SkillButton[] _skillButtons = new SkillButton[5];
        [SerializeField] private PauseMenu _pauseMenu;
        [SerializeField] private StoryPlayer _story;
        [SerializeField] private BattleAmbience _ambience;
        [SerializeField] private LexiconPanel _lexicon;

        [Header("Turn timer")]
        [Tooltip("Seconds the player has to attack each turn. 0 = no limit.")]
        [Min(0f)]
        [SerializeField] private float _turnTimeLimit = 30f;

        [Tooltip("Seconds per turn against a boss. 0 = no limit.")]
        [Min(0f)]
        [SerializeField] private float _bossTurnTimeLimit = 25f;

        [Header("Pacing")]
        [Min(0f)]
        [SerializeField] private float _enemyTurnDelay = 0.45f;

        [Min(0f)]
        [SerializeField] private float _endDelay = 1.3f;

        private readonly List<CharacterData> _companions = new List<CharacterData>();
        private int[] _cooldowns = new int[0];

        private Combatant _hero;
        private Combatant _enemy;
        private EnemyData _enemyData;
        private CharacterView _activeEnemyView;
        private EnemyAI _ai;
        private EnemyIntent _intent;
        private BattleStats _stats;
        private int _streak;
        private InkMeter _ink = new InkMeter();
        private SecretWord _secret;
        private int _hasteSeconds;
        private int _guardianIndex;
        private bool _swapUsed;
        private bool _acting;
        private bool _ready;
        private int _trayCount;
        private float _turnLimit;
        private float _timeLeft;
        private int _lastTickSecond;
        private bool _phaseTwo;

        private static readonly Color PraiseColor = new Color(1f, 0.92f, 0.55f, 1f);
        private static readonly Color StreakColor = new Color(0.55f, 0.95f, 1f, 1f);
        private static readonly Color ChargeColor = new Color(1f, 0.55f, 0.45f, 1f);
        private static readonly Color LockColor = new Color(0.55f, 0.75f, 1f, 1f);
        private static readonly Color HasteColor = new Color(1f, 0.85f, 0.35f, 1f);
        private static readonly Color BurstColor = new Color(1f, 0.82f, 0.3f, 1f);
        private const float MinHastedTurn = 8f;
        private static readonly Color EmeraldColor = new Color(0.35f, 1f, 0.55f, 1f);
        private static readonly Color RubyColor = new Color(1f, 0.35f, 0.4f, 1f);

        private TurnManager Turns => TurnManager.Instance;
        private BoardManager Board => BoardManager.Instance;
        private CharacterData Guardian => _guardianIndex >= 0 && _guardianIndex < _companions.Count ? _companions[_guardianIndex] : null;
        private bool Paused => _pauseMenu != null && _pauseMenu.IsOpen;

        // ---------------- Setup ----------------

        private void Start()
        {
            StartCoroutine(SetupRoutine());
        }

        private IEnumerator SetupRoutine()
        {
            while (!DictionaryManager.Exists || !DictionaryManager.Instance.IsReady)
            {
                yield return null;
            }

            BattleSession session = GameManager.Instance.EnsureSession();
            ChapterData chapter = GameManager.Instance.CurrentChapter;
            BattleData battle = GameManager.Instance.CurrentBattle;
            if (chapter == null || battle == null || battle.Enemy == null)
            {
                Debug.LogError("[Lexoria] Battle has no chapter or enemy data. Run Lexoria > Build Project.");
                yield break;
            }

            session.HeroHpAtBattleStart = session.HeroHp;
            ResourceManager resources = ResourceManager.Instance;
            CharacterData heroData = resources.Hero;
            _enemyData = battle.Enemy;
            _stats = new BattleStats { EnemyName = _enemyData.DisplayName };
            _streak = 0;

            if (_background != null)
            {
                _background.sprite = battle.BackgroundOverride != null ? battle.BackgroundOverride : chapter.Background;
            }

            if (_ambience != null)
            {
                _ambience.SetColor(Color.Lerp(chapter.Accent, Color.white, 0.45f));
            }

            _hero = new Combatant(heroData.DisplayName, heroData.MaxHp, session.HeroHp, 0);
            _enemy = new Combatant(_enemyData.DisplayName, _enemyData.MaxHp, _enemyData.MaxHp, _enemyData.Armour);
            _hero.Changed += _ => RefreshCombatants();
            _enemy.Changed += _ => RefreshCombatants();
            _ai = new EnemyAI(_enemyData, battle.BoardSeed != 0 ? new SeededRandom(battle.BoardSeed ^ 0x5bd1e995) : SeededRandom.FromTime());

            _heroView.Setup(heroData.Sprite, 1f, heroData.Animator);
            _heroView.StartIdle();
            _heroHp.Mode = HPBar.DisplayMode.Hearts;
            _heroHp.SetName(heroData.DisplayName);
            _heroHp.Set(_hero.Hp, _hero.MaxHp, false);

            bool boss = _enemyData.IsBoss;
            _enemyView.gameObject.SetActive(!boss);
            _bossView.gameObject.SetActive(boss);
            _activeEnemyView = boss ? _bossView : _enemyView;
            _activeEnemyView.Setup(_enemyData.Sprite, _enemyData.Scale, _enemyData.Animator);
            _activeEnemyView.StartIdle();
            _enemyHp.Mode = HPBar.DisplayMode.Fill;
            _enemyHp.SetName(_enemyData.DisplayName);
            _enemyHp.Set(_enemy.Hp, _enemy.MaxHp, false);

            _companions.Clear();
            // Guardians join one per chapter, as in the story (Fang, Atlas, Bram, Iris, Dr. Marrow).
            for (int i = 0; i < resources.Companions.Count && i < Mathf.Max(1, chapter.Number); i++)
            {
                _companions.Add(resources.Companions[i]);
            }

            _cooldowns = new int[_companions.Count];
            for (int i = 0; i < _companions.Count; i++)
            {
                SkillData skill = _companions[i].Skill;
                _cooldowns[i] = skill != null ? skill.StartingCooldown : 0;
            }

            for (int i = 0; i < _skillButtons.Length; i++)
            {
                SkillButton button = _skillButtons[i];
                if (button == null)
                {
                    continue;
                }

                bool used = i < _companions.Count;
                button.gameObject.SetActive(used);
                if (used)
                {
                    int index = i;
                    button.Bind(_companions[i], () => UseSkill(index), () => SetGuardian(index));
                }
            }

            _guardianIndex = 0;
            if (Guardian != null)
            {
                _guardianView.Setup(Guardian.Sprite, 1f, Guardian.Animator);
                _guardianView.StartIdle();
                _hud.SetGuardian(Guardian.DisplayName);
            }

            _hud.SetStage(chapter.Number, session.BattleIndex + 1, chapter.Battles.Count, boss);
            if (_hud.PauseButton != null)
            {
                _hud.PauseButton.onClick.AddListener(() =>
                {
                    if (!Turns.Phase.Equals(TurnPhase.BattleOver))
                    {
                        _pauseMenu.Toggle();
                    }
                });
            }

            if (_attackButton != null)
            {
                _attackButton.onClick.AddListener(OnAttackPressed);
            }

            if (_scrambleButton != null)
            {
                _scrambleButton.onClick.AddListener(OnScramblePressed);
            }

            if (_clearButton != null)
            {
                _clearButton.onClick.AddListener(OnClearPressed);
            }

            if (_wordTray != null)
            {
                _wordTray.SetClickHandler(index => Board.RemoveFromWord(index));
                _wordTray.Show(null, null);
            }

            _pauseMenu.PauseChanged += OnPauseChanged;
            Board.SelectionChanged += OnSelectionChanged;
            Board.WordSubmitted += OnWordSubmitted;
            _ink = new InkMeter();
            _hasteSeconds = 0;
            _secret = PickSecretWord(_enemyData, battle.BoardSeed);
            Board.WantedWord = _secret != null ? _secret.Word : null;
            RefreshLexicon(false);
            Board.Initialize(chapter, resources.Tiles, battle.BoardSeed);

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic(boss ? MusicId.Boss : MusicId.Battle);
            }

            Turns.ResetForBattle();
            _wordDisplay.ShowHint();
            if (session.BattleIndex == 0)
            {
                if (chapter.Number == 1 && SaveManager.Exists && !SaveManager.Instance.Data.PrologueSeen)
                {
                    yield return PlayStory("prologue");
                    SaveManager.Instance.Data.PrologueSeen = true;
                    SaveManager.Instance.Save();
                }

                yield return PlayStory(StoryScript.ChapterKey(chapter.Number, "intro"));
            }

            StartCoroutine(EnemyEntrance());
            yield return Board.PlayIntro();
            if (boss)
            {
                yield return PlayStory(StoryScript.ChapterKey(chapter.Number, "boss"));
            }

            _turnLimit = boss ? _bossTurnTimeLimit : _turnTimeLimit;
            _intent = _ai.ChooseIntent(1, _enemy);
            _ready = true;
            BeginPlayerTurn();
        }

        private IEnumerator EnemyEntrance()
        {
            _activeEnemyView.SetMoving(true);
            yield return AnimationManager.Instance.SlideIn(_activeEnemyView.Rect, new Vector2(500f, 0f));
            _activeEnemyView.SetMoving(false);
        }

        protected override void OnShutdown()
        {
            if (BoardManager.Instance != null)
            {
                BoardManager.Instance.SelectionChanged -= OnSelectionChanged;
                BoardManager.Instance.WordSubmitted -= OnWordSubmitted;
            }

            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (!_ready || InputManager.Instance == null)
            {
                return;
            }

            // Board busy state changes inside coroutines, so keep the buttons in step.
            RefreshWordButtons();
            TickTurnTimer();

            if (Board.InputEnabled)
            {
                // A clicked button stays "selected" and would also fire on Enter; the keyboard belongs to the board.
                EventSystem events = EventSystem.current;
                if (events != null && events.currentSelectedGameObject != null)
                {
                    events.SetSelectedGameObject(null);
                }

                if (InputManager.Instance.SubmitPressed)
                {
                    OnAttackPressed();
                }
            }

            if (InputManager.Instance.PausePressed && Turns.Phase != TurnPhase.BattleOver && !UIManager.Instance.IsPopupOpen)
            {
                _pauseMenu.Toggle();
            }
        }

        private void OnPauseChanged(bool paused)
        {
            UpdateBoardInput();
        }

        private void UpdateBoardInput()
        {
            Board.InputEnabled = _ready && !Paused && !_acting && Turns.PlayerCanAct;
            RefreshSkills();
            RefreshWordButtons();
        }

        private void RefreshWordButtons()
        {
            bool canAct = Board.InputEnabled && !Board.IsBusy;
            if (_attackButton != null)
            {
                _attackButton.interactable = canAct && Board.CanSubmit;
            }

            if (_scrambleButton != null)
            {
                _scrambleButton.interactable = canAct;
            }

            if (_clearButton != null)
            {
                _clearButton.interactable = canAct && !Board.Selection.IsEmpty;
            }
        }

        // ---------------- Word buttons ----------------

        private void OnAttackPressed()
        {
            if (!_ready || _acting || Paused || !Turns.PlayerCanAct)
            {
                return;
            }

            if (!Board.Submit())
            {
                PlaySfx(SfxId.InvalidWord);
                if (!Board.Selection.IsEmpty)
                {
                    StartCoroutine(Board.RejectSelection());
                }
            }
        }

        private void OnClearPressed()
        {
            if (!_ready || _acting || Paused || !Turns.PlayerCanAct || Board.IsBusy)
            {
                return;
            }

            PlaySfx(SfxId.Deselect);
            Board.CancelSelection();
        }

        private void OnScramblePressed()
        {
            if (!_ready || _acting || Paused || !Turns.PlayerCanAct || Board.IsBusy)
            {
                return;
            }

            StartCoroutine(ScrambleRoutine());
        }

        /// <summary>Redraws every letter. Costs the turn, so the enemy acts next.</summary>
        private IEnumerator ScrambleRoutine()
        {
            Turns.BeginResolving();
            UpdateBoardInput();
            _streak = 0;
            _hud.SetCombo(0);
            _hud.ShowMessage(Loc.Get("battle.scrambled"));
            PlaySfx(SfxId.Skill, 0.9f);
            yield return Board.Reroll(0);
            yield return EnemyTurn();
        }

        // ---------------- Turn flow ----------------

        private void TickTurnTimer()
        {
            if (_turnLimit <= 0f)
            {
                return;
            }

            if (!Turns.PlayerCanAct)
            {
                _hud.HideTimer();
                return;
            }

            // The clock waits while the game is paused, a skill plays or the board is moving.
            if (!Paused && !_acting && !Board.IsBusy)
            {
                _timeLeft -= Time.deltaTime;
            }

            _hud.SetTimer(_timeLeft, _turnLimit);
            int second = Mathf.CeilToInt(_timeLeft);
            if (second <= 5 && second > 0 && second != _lastTickSecond)
            {
                _lastTickSecond = second;
                PlaySfx(SfxId.Click, 1.6f);
            }

            if (_timeLeft <= 0f && !_acting && !Board.IsBusy)
            {
                StartCoroutine(TimeUpRoutine());
            }
        }

        /// <summary>Time ran out: the turn is lost and the enemy acts.</summary>
        private IEnumerator TimeUpRoutine()
        {
            Turns.BeginResolving();
            UpdateBoardInput();
            _hud.HideTimer();
            _streak = 0;
            _hud.SetCombo(0);
            PlaySfx(SfxId.InvalidWord, 0.8f);
            _hud.ShowBanner(Loc.Get("battle.timeup"));
            _hud.ShowMessage(Loc.Get("battle.timeup.detail"));
            Board.CancelSelection();
            yield return new WaitForSeconds(0.6f);
            yield return EnemyTurn();
        }

        private void BeginPlayerTurn()
        {
            _timeLeft = _hasteSeconds > 0 && _turnLimit > 0f ? Mathf.Max(MinHastedTurn, _turnLimit - _hasteSeconds) : _turnLimit;
            _hasteSeconds = 0;
            _lastTickSecond = -1;
            _swapUsed = false;
            Turns.BeginPlayerTurn();
            _hud.SetTurn(Turns.TurnNumber);
            _hud.ShowBanner(Loc.Get("battle.yourturn"));
            if (_secret != null && !_secret.Found && Turns.TurnNumber > 1)
            {
                _secret.RevealNext();
                RefreshLexicon(true);
            }
            RefreshAll();
            UpdateBoardInput();
        }

        private void OnSelectionChanged(WordSelection selection)
        {
            if (_wordTray != null)
            {
                int before = _trayCount;
                _wordTray.Show(selection.Tiles, TraySprite);
                _trayCount = selection.Count;
                if (_trayCount > before)
                {
                    _wordTray.PopLast(_trayCount);
                }
            }

            RefreshWordButtons();
            if (selection.IsEmpty)
            {
                _wordDisplay.ShowHint();
                return;
            }

            string word = selection.Word;
            int letters = selection.LetterCount;
            if (letters < DictionaryManager.MinimumWordLength)
            {
                _wordDisplay.Show(word, WordDisplay.WordState.Building, Loc.Get("battle.word.short"), string.Empty);
                return;
            }

            if (!Board.IsWordValid(word, letters))
            {
                _wordDisplay.Show(word, WordDisplay.WordState.Building, Loc.Get("battle.word.invalid"), string.Empty);
                return;
            }

            var submission = new WordSubmission { Word = word, LetterCount = letters, IsValid = true };
            submission.Tiles.AddRange(selection.Tiles);
            WordCategory category = ResourceManager.Instance.Words.GetCategory(word);
            WordCast cast = submission.ToCast(category);
            DamageResult preview = DamageCalculator.Calculate(cast, DamageCalculator.NextStreak(_streak, cast), Guardian, _enemyData.WeakCategory, _enemy.Armour);
            int total = preview.Final + preview.PounceDamage;
            _wordDisplay.Show(word, WordDisplay.WordState.Valid, Loc.Format("battle.word.damage", total), CategoryText(category));
        }

        /// <summary>Plays a story scene once per run; retrying a battle does not repeat it.</summary>
        private IEnumerator PlayStory(string key)
        {
            BattleSession session = GameManager.Instance.Session;
            if (_story == null || (session != null && !session.StoryShown.Add(key)))
            {
                yield break;
            }

            yield return _story.Play(key, PortraitFor);
        }

        /// <summary>Story portraits: the hero, any Guardian, or an enemy of this chapter.</summary>
        private Sprite PortraitFor(string speaker)
        {
            ResourceManager resources = ResourceManager.Instance;
            if (resources.Hero != null && (speaker == resources.Hero.DisplayName || speaker == StoryScript.Hero))
            {
                return resources.Hero.Sprite;
            }

            foreach (CharacterData companion in resources.Companions)
            {
                if (companion.DisplayName == speaker)
                {
                    return companion.Sprite;
                }
            }

            ChapterData chapter = GameManager.Instance.CurrentChapter;
            if (chapter != null)
            {
                foreach (BattleData battle in chapter.Battles)
                {
                    if (battle.Enemy != null && battle.Enemy.DisplayName == speaker)
                    {
                        return battle.Enemy.Sprite;
                    }
                }
            }

            return null;
        }

        /// <summary>Shows where the gem from a long word landed.</summary>
        private void AnnounceGem()
        {
            BoardTile gem = Board.CreatedGem;
            if (gem == null)
            {
                return;
            }

            string key = gem.Modifier == TileModifier.Ruby ? "gem.ruby" : gem.Modifier == TileModifier.Emerald ? "gem.emerald" : "gem.amber";
            Color color = gem.Modifier == TileModifier.Ruby ? RubyColor : gem.Modifier == TileModifier.Emerald ? EmeraldColor : PraiseColor;
            Vector3 position = Board.TileWorldPosition(gem);
            EffectManager.Instance.Burst(position, color, 220f);
            EffectManager.Instance.Sparks(position, color, 10, 380f);
            EffectManager.Instance.SpawnText(position, Loc.Get(key), color, 0.9f, new Vector2(0f, 60f));
            PlaySfx(SfxId.Skill, 1.3f);
        }

        /// <summary>Bookworm-style praise for long words.</summary>
        private void ShowWordPraise(int letters, Vector3 boardCenter)
        {
            string key = letters >= 10 ? "praise.10" : letters >= 8 ? "praise.8" : letters >= 7 ? "praise.7" : letters >= 6 ? "praise.6" : letters >= 5 ? "praise.5" : null;
            if (key == null)
            {
                return;
            }

            float scale = Mathf.Lerp(1.2f, 2.1f, (letters - 5) / 5f);
            EffectManager.Instance.Callout(boardCenter, Loc.Get(key), PraiseColor, scale);
            if (letters >= 7)
            {
                EffectManager.Instance.Flash(new Color(1f, 0.95f, 0.7f, 0.25f), 0.3f);
            }
        }

        /// <summary>Bosses visibly change phase once, at half HP.</summary>
        private IEnumerator CheckBossPhase()
        {
            if (_phaseTwo || !_enemyData.IsBoss || _enemy.IsDead || _enemy.Hp > _enemy.MaxHp / 2)
            {
                yield break;
            }

            _phaseTwo = true;
            _hud.ShowBanner(Loc.Format("battle.phase", _enemyData.DisplayName));
            EffectManager.Instance.Shake(22f, 0.5f);
            EffectManager.Instance.Flash(new Color(CurseColor.r, CurseColor.g, CurseColor.b, 0.45f), 0.6f);
            yield return _activeEnemyView.PlayPhaseTransition(CurseColor);
        }

        private Sprite TraySprite(BoardTile tile)
        {
            ChapterData chapter = GameManager.Instance.CurrentChapter;
            return chapter != null ? chapter.GetLetterSprite(tile.Data.SpriteIndex) : null;
        }

        /// <summary>Secret word: from the enemy's weak category when possible, else any category word.</summary>
        private static SecretWord PickSecretWord(EnemyData enemy, int seed)
        {
            WordDatabase words = ResourceManager.Instance.Words;
            if (words == null || !DictionaryManager.Exists)
            {
                return null;
            }

            SeededRandom random = seed != 0 ? new SeededRandom(seed ^ 0x2f6b1a73) : SeededRandom.FromTime();
            System.Func<string, bool> valid = DictionaryManager.Instance.IsValid;
            WordCategory category = enemy.WeakCategory;
            string word = null;
            if (category != WordCategory.None)
            {
                foreach (CategoryWordList list in words.Categories)
                {
                    if (list != null && list.Category == category)
                    {
                        word = SecretWord.Pick(list.Words, random, valid);
                        break;
                    }
                }
            }

            if (word == null)
            {
                word = SecretWord.Pick(words.AllCategoryWords(), random, valid);
                category = word != null ? words.GetCategory(word) : WordCategory.None;
            }

            return word != null ? new SecretWord(word, category) : null;
        }

        private void RefreshLexicon(bool punch)
        {
            if (_lexicon == null)
            {
                return;
            }

            _lexicon.SetInk(_ink.Value, _ink.Ready);
            if (_secret == null)
            {
                _lexicon.SetSecret(null, false, false);
                return;
            }

            string text = _secret.Found
                ? Loc.Format("secret.done", _secret.Word.ToUpperInvariant())
                : _secret.Category != WordCategory.None
                    ? Loc.Format("secret.label.category", Loc.Get("category." + (int)_secret.Category), _secret.Masked)
                    : Loc.Format("secret.label", _secret.Masked);
            _lexicon.SetSecret(text, _secret.Found, punch);
        }

        private static string CategoryText(WordCategory category)
        {
            return category == WordCategory.None ? string.Empty : Loc.Format("battle.category", Loc.Get("category." + (int)category));
        }

        private void OnWordSubmitted(WordSubmission submission)
        {
            if (!Turns.PlayerCanAct || _acting)
            {
                Board.CancelSelection();
                return;
            }

            Turns.BeginResolving();
            UpdateBoardInput();
            StartCoroutine(submission.IsValid ? ResolveWord(submission) : ResolveInvalid(submission));
        }

        private IEnumerator ResolveWord(WordSubmission submission)
        {
            WordCategory category = ResourceManager.Instance.Words.GetCategory(submission.Word);
            WordCast cast = submission.ToCast(category);
            _streak = DamageCalculator.NextStreak(_streak, cast);
            CharacterData guardian = Guardian;
            DamageResult result = DamageCalculator.Calculate(cast, _streak, guardian, _enemyData.WeakCategory, _enemy.Armour);
            bool secretHit = _secret != null && _secret.TryMatch(submission.Word);
            bool burst = _ink.Ready;
            float bonus = (burst ? InkMeter.BurstMultiplier : 1f) * (secretHit ? SecretWord.DamageMultiplier : 1f);
            if (bonus > 1f)
            {
                result.Final = Mathf.RoundToInt(result.Final * bonus);
            }

            if (burst)
            {
                _ink.Consume();
            }

            _stats.RecordWord(submission.Word, result.Final + result.PounceDamage);
            _hud.SetCombo(_streak);
            _wordDisplay.Show(submission.Word, WordDisplay.WordState.Valid, Loc.Format("battle.word.damage", result.Final + result.PounceDamage), CategoryText(category));
            PlaySfx(SfxId.ValidWord, 1f + 0.04f * cast.LetterCount);

            EffectManager fx = EffectManager.Instance;
            Vector3 boardCenter = Board.SelectionCenterWorld(submission.Cells);
            Vector3 enemyPosition = _activeEnemyView.Rect.position;
            fx.Burst(boardCenter, new Color(1f, 0.9f, 0.5f, 0.8f), 200f + 30f * cast.LetterCount);
            fx.Sparks(boardCenter, PraiseColor, 6 + cast.LetterCount * 2, 420f + 30f * cast.LetterCount);
            ShowWordPraise(cast.LetterCount, boardCenter);
            if (_streak >= 2)
            {
                fx.Callout(_heroView.Rect.position, Loc.Format("battle.combo", _streak) + "!", StreakColor, 1.05f);
            }

            Coroutine consume = StartCoroutine(Board.ConsumeSelection(submission));
            if (secretHit)
            {
                PlaySfx(SfxId.Skill, 1.2f);
                _hud.ShowBanner(Loc.Get("secret.found"));
                fx.Callout(boardCenter, submission.Word.ToUpperInvariant(), EmeraldColor, 1.5f);
                fx.Sparks(boardCenter, EmeraldColor, 30, 700f);
                RefreshLexicon(true);
            }

            if (burst)
            {
                fx.Callout(_heroView.Rect.position, Loc.Get("burst.go"), BurstColor, 1.5f);
                fx.Flash(new Color(BurstColor.r, BurstColor.g, BurstColor.b, 0.4f), 0.35f);
                fx.PunchZoom(1.2f);
                fx.Sparks(_heroView.Rect.position, BurstColor, 26, 650f);
                yield return _heroView.PlayBuff(BurstColor);
            }

            Color streamColor = burst ? BurstColor : result.Critical ? EffectManager.CritColor : PraiseColor;
            fx.Stream(boardCenter, enemyPosition, streamColor, (6 + cast.LetterCount) * (burst ? 2 : 1), 0.38f);
            yield return _heroView.PlayAttack();

            _enemy.LoseHp(result.Final);
            PlaySfx(SfxId.Hit, result.Critical ? 0.85f : 1f);
            bool big = result.Critical || cast.LetterCount >= 7;
            fx.HitPause(result.Critical ? 0.12f : cast.LetterCount >= 6 ? 0.08f : 0.05f);
            fx.SpawnText(enemyPosition, result.Final.ToString(), result.Critical ? EffectManager.CritColor : EffectManager.DamageColor, result.Critical ? 1.7f : Mathf.Lerp(1.1f, 1.5f, (cast.LetterCount - 3) / 7f));
            fx.Burst(enemyPosition, result.Critical ? EffectManager.CritColor : Color.white, big ? 380f : 260f);
            fx.Sparks(enemyPosition, result.Critical ? EffectManager.CritColor : Color.white, big ? 22 : 12);
            fx.Shake(result.Critical ? 24f : 8f + 2f * cast.LetterCount);
            if (result.Critical)
            {
                fx.PunchZoom(1f);
                fx.Flash(new Color(1f, 0.95f, 0.8f, 0.45f), 0.3f);
                fx.SpawnText(enemyPosition, Loc.Get("battle.crit"), EffectManager.CritColor, 1.3f, new Vector2(0f, 140f));
            }

            if (result.Weakness)
            {
                EffectManager.Instance.SpawnText(enemyPosition, Loc.Get("battle.weak"), EffectManager.CritColor, 0.9f, new Vector2(0f, -110f));
            }

            yield return _activeEnemyView.PlayHit();
            yield return CheckBossPhase();

            if (result.PounceDamage > 0 && !_enemy.IsDead && guardian != null)
            {
                yield return _guardianView.PlayAttack();
                _enemy.LoseHp(result.PounceDamage);
                PlaySfx(SfxId.Hit, 1.2f);
                EffectManager.Instance.SpawnText(enemyPosition, Loc.Get("battle.pounce") + " " + result.PounceDamage, EffectManager.DamageColor, 1f);
                yield return _activeEnemyView.PlayHit();
            }

            ApplyGuardianBonus(guardian, category);
            if (cast.EmeraldCount > 0)
            {
                int healed = _hero.Heal(Mathf.Max(1, DamageCalculator.RoundHalfAway(_hero.MaxHp * DamageCalculator.EmeraldHealShare * cast.EmeraldCount)));
                if (healed > 0)
                {
                    PlaySfx(SfxId.Heal);
                    EffectManager.Instance.SpawnText(_heroView.Rect.position, "+" + healed, EffectManager.HealColor, 1.1f);
                    EffectManager.Instance.Sparks(_heroView.Rect.position, EmeraldColor, 12);
                }
            }

            yield return consume;
            AnnounceGem();
            if (burst && Board.Cleanse() > 0)
            {
                _hud.ShowMessage(Loc.Get("burst.cleansed"));
            }

            if (secretHit)
            {
                int restored = _hero.Heal(Mathf.Max(1, Mathf.RoundToInt(_hero.MaxHp * SecretWord.HealShare)));
                if (restored > 0)
                {
                    PlaySfx(SfxId.Heal);
                    fx.SpawnText(_heroView.Rect.position, "+" + restored, EffectManager.HealColor, 1.2f);
                }

                _ink.Fill();
                Board.WantedWord = null;
                _hud.ShowMessage(Loc.Get("secret.reward"));
            }
            else if (_ink.Add(cast.LetterCount, cast.AmberCount + cast.EmeraldCount + cast.RubyCount))
            {
                PlaySfx(SfxId.Shield, 1.3f);
                fx.Callout(_heroView.Rect.position, Loc.Get("burst.ready"), BurstColor, 1.2f);
                _hud.ShowMessage(Loc.Get("burst.hint"));
            }

            RefreshLexicon(false);

            if (_enemy.IsDead)
            {
                yield return Victory();
                yield break;
            }

            yield return EnemyTurn();
        }

        private void ApplyGuardianBonus(CharacterData guardian, WordCategory category)
        {
            if (guardian == null || category == WordCategory.None || guardian.GuardianCategory != category)
            {
                return;
            }

            Vector3 heroPosition = _heroView.Rect.position;
            switch (guardian.GuardianBonus)
            {
                case GuardianBonus.Heal:
                    int healed = _hero.Heal(Mathf.RoundToInt(guardian.GuardianAmount));
                    if (healed > 0)
                    {
                        PlaySfx(SfxId.Heal);
                        EffectManager.Instance.SpawnText(heroPosition, "+" + healed, EffectManager.HealColor);
                        StartCoroutine(_heroView.PlayBuff(EffectManager.HealColor));
                    }

                    break;
                case GuardianBonus.Shield:
                    int shield = Mathf.RoundToInt(guardian.GuardianAmount);
                    _hero.Statuses.Add(StatusType.Shield, 0, shield);
                    _hero.NotifyChanged();
                    PlaySfx(SfxId.Shield);
                    EffectManager.Instance.SpawnText(heroPosition, Loc.Get("status.shield") + " +" + shield, ShieldColor);
                    break;
                case GuardianBonus.Dodge:
                    _hero.Statuses.Add(StatusType.Dodge, 0);
                    _hero.NotifyChanged();
                    EffectManager.Instance.SpawnText(heroPosition, Loc.Get("status.dodge"), ShieldColor);
                    break;
            }
        }

        private IEnumerator ResolveInvalid(WordSubmission submission)
        {
            _streak = 0;
            _hud.SetCombo(0);
            PlaySfx(SfxId.InvalidWord);
            _wordDisplay.Show(submission.Word, WordDisplay.WordState.Invalid, Loc.Get("battle.word.invalid"), string.Empty);
            _hud.ShowMessage(Loc.Format("battle.word.miss", submission.Word.ToUpperInvariant()));
            yield return Board.RejectSelection();
            yield return EnemyTurn();
        }

        private IEnumerator EnemyTurn()
        {
            Turns.BeginEnemyTurn();
            UpdateBoardInput();
            _enemy.Statuses.TickDurations(StatusType.Guard);
            _hud.ShowBanner(Loc.Get("battle.enemyturn"));
            yield return new WaitForSeconds(_enemyTurnDelay);

            Vector3 heroPosition = _heroView.Rect.position;
            Vector3 enemyPosition = _activeEnemyView.Rect.position;

            if (_enemy.Statuses.Has(StatusType.Stun))
            {
                _enemy.Statuses.Remove(StatusType.Stun);
                _enemy.NotifyChanged();
                EffectManager.Instance.SpawnText(enemyPosition, Loc.Get("battle.stunned"), EffectManager.InfoColor);
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                yield return ExecuteIntent(_intent, heroPosition, enemyPosition);
            }

            if (_hero.IsDead)
            {
                yield return Defeat();
                yield break;
            }

            yield return RoundEnd(heroPosition);
        }

        private IEnumerator ExecuteIntent(EnemyIntent intent, Vector3 heroPosition, Vector3 enemyPosition)
        {
            switch (intent.Type)
            {
                case EnemyActionType.Attack:
                case EnemyActionType.HeavyAttack:
                case EnemyActionType.Drain:
                {
                    bool heavy = intent.Type == EnemyActionType.HeavyAttack;
                    if (heavy)
                    {
                        EffectManager.Instance.SpawnText(enemyPosition, "!", EffectManager.CritColor, 1.6f, new Vector2(0f, 150f));
                    }

                    // Wind-up: the player sees the blow coming before it lands.
                    yield return _activeEnemyView.PlayCharge(heavy ? 0.6f : 0.28f, heavy ? EffectManager.CritColor : ChargeColor);
                    yield return _activeEnemyView.PlayAttack(heavy && _enemyData.IsBoss);
                    HitResult hit = _hero.TakeHit(intent.Amount);
                    yield return ShowHeroHit(hit, heroPosition, heavy);
                    if (intent.Type == EnemyActionType.Drain && hit.Dealt > 0)
                    {
                        int drained = _enemy.Heal(Mathf.CeilToInt(hit.Dealt * 0.5f));
                        if (drained > 0)
                        {
                            EffectManager.Instance.SpawnText(enemyPosition, "+" + drained, EffectManager.HealColor);
                        }
                    }

                    break;
                }

                case EnemyActionType.Poison:
                    yield return _activeEnemyView.PlayCharge(0.25f, PoisonColor);
                    yield return _activeEnemyView.PlayAttack();
                    _hero.Statuses.Add(StatusType.Poison, Mathf.Max(1, intent.Duration), intent.Amount);
                    _hero.NotifyChanged();
                    EffectManager.Instance.Burst(heroPosition, PoisonColor);
                    EffectManager.Instance.SpawnText(heroPosition, Loc.Get("status.poison"), PoisonColor);
                    PlaySfx(SfxId.HeroHurt, 0.8f);
                    yield return new WaitForSeconds(0.4f);
                    break;

                case EnemyActionType.Curse:
                    yield return AnimationManager.Instance.Pop(_activeEnemyView.Rect, 1.1f, 0.35f);
                    Board.ApplyModifier(TileModifier.Cursed, intent.Amount);
                    EffectManager.Instance.Flash(new Color(CurseColor.r, CurseColor.g, CurseColor.b, 0.35f));
                    yield return new WaitForSeconds(0.4f);
                    break;

                case EnemyActionType.Lock:
                    yield return _activeEnemyView.PlayCharge(0.3f, LockColor);
                    yield return AnimationManager.Instance.Pop(_activeEnemyView.Rect, 1.1f, 0.3f);
                    Board.ApplyModifier(TileModifier.Locked, intent.Amount, Mathf.Max(1, intent.Duration));
                    EffectManager.Instance.Flash(new Color(LockColor.r, LockColor.g, LockColor.b, 0.3f));
                    _hud.ShowMessage(Loc.Get("battle.locked"));
                    PlaySfx(SfxId.Shield, 0.6f);
                    yield return new WaitForSeconds(0.4f);
                    break;

                case EnemyActionType.Haste:
                    yield return _activeEnemyView.PlayCharge(0.3f, HasteColor);
                    _hasteSeconds += intent.Amount;
                    EffectManager.Instance.Flash(new Color(HasteColor.r, HasteColor.g, HasteColor.b, 0.25f));
                    EffectManager.Instance.SpawnText(enemyPosition, Loc.Format("intent.haste", intent.Amount), HasteColor);
                    _hud.ShowMessage(Loc.Format("battle.haste", intent.Amount));
                    PlaySfx(SfxId.Click, 0.6f);
                    yield return new WaitForSeconds(0.35f);
                    break;

                case EnemyActionType.Heal:
                    int healed = _enemy.Heal(intent.Amount);
                    PlaySfx(SfxId.Heal, 0.8f);
                    EffectManager.Instance.SpawnText(enemyPosition, "+" + healed, EffectManager.HealColor);
                    yield return _activeEnemyView.PlayBuff(EffectManager.HealColor);
                    break;

                case EnemyActionType.Guard:
                    _enemy.Statuses.Add(StatusType.Guard, 1, intent.Amount);
                    _enemy.NotifyChanged();
                    PlaySfx(SfxId.Shield, 0.7f);
                    EffectManager.Instance.SpawnText(enemyPosition, Loc.Format("intent.guard", intent.Amount), ShieldColor);
                    yield return _activeEnemyView.PlayBuff(ShieldColor);
                    break;
            }
        }

        private IEnumerator ShowHeroHit(HitResult hit, Vector3 heroPosition, bool heavy)
        {
            if (hit.Dodged)
            {
                EffectManager.Instance.SpawnText(heroPosition, Loc.Get("battle.dodge"), ShieldColor, 1.1f);
                yield return AnimationManager.Instance.Lunge(_heroView.Rect, Vector2.left, 60f, 0.25f);
                yield break;
            }

            if (hit.Absorbed > 0)
            {
                PlaySfx(SfxId.Shield);
                EffectManager.Instance.SpawnText(heroPosition, Loc.Get("status.shield") + " -" + hit.Absorbed, ShieldColor, 0.9f, new Vector2(0f, 110f));
            }

            if (hit.Dealt > 0)
            {
                PlaySfx(SfxId.HeroHurt);
                EffectManager.Instance.HitPause(heavy ? 0.1f : 0.04f);
                EffectManager.Instance.Sparks(heroPosition, EffectManager.HurtColor, heavy ? 18 : 10);
                EffectManager.Instance.SpawnText(heroPosition, "-" + hit.Dealt, EffectManager.HurtColor, heavy ? 1.5f : 1.15f);
                EffectManager.Instance.Flash(new Color(1f, 0f, 0f, heavy ? 0.35f : 0.2f));
                EffectManager.Instance.Shake(heavy ? 22f : 12f);
                yield return _heroView.PlayHit();
            }
        }

        private IEnumerator RoundEnd(Vector3 heroPosition)
        {
            StatusEffect poison = _hero.Statuses.Get(StatusType.Poison);
            if (poison != null)
            {
                int dealt = _hero.LoseHp(poison.Amount);
                EffectManager.Instance.SpawnText(heroPosition, "-" + dealt, PoisonColor);
                _hero.Statuses.TickDurations(StatusType.Poison);
                yield return new WaitForSeconds(0.35f);
                if (_hero.IsDead)
                {
                    yield return Defeat();
                    yield break;
                }
            }

            _hero.Statuses.TickDurations(StatusType.DefenceUp);
            Board.TickLocks();
            for (int i = 0; i < _cooldowns.Length; i++)
            {
                _cooldowns[i] = Mathf.Max(0, _cooldowns[i] - 1);
            }

            _intent = _ai.ChooseIntent(Turns.EnemyTurnNumber + 1, _enemy);
            BeginPlayerTurn();
        }

        private IEnumerator Victory()
        {
            Turns.EndBattle();
            UpdateBoardInput();
            _stats.Turns = Turns.TurnNumber;
            _hud.HideTimer();
            EffectManager fx = EffectManager.Instance;
            Vector3 enemyPosition = _activeEnemyView.Rect.position;
            fx.HitPause(0.18f);
            fx.PunchZoom(1.2f);
            fx.Shake(26f, 0.4f);
            fx.Flash(new Color(1f, 1f, 1f, 0.5f), 0.4f);
            yield return _activeEnemyView.PlayDefeat();
            fx.Sparks(enemyPosition, PraiseColor, 30, 700f, 30f);
            PlaySfx(SfxId.Victory);
            _hud.ShowBanner(Loc.Get("victory.title"));
            _heroView.PlayVictory();
            if (Guardian != null)
            {
                _guardianView.PlayVictory();
            }

            for (int i = 0; i < 3; i++)
            {
                fx.Sparks(_heroView.Rect.position, i % 2 == 0 ? PraiseColor : StreakColor, 14, 650f);
                yield return new WaitForSeconds(0.25f);
            }

            yield return new WaitForSeconds(_endDelay);
            if (_enemyData.IsBoss)
            {
                _heroView.StopIdle();
                ChapterData chapter = GameManager.Instance.CurrentChapter;
                int number = chapter != null ? chapter.Number : 0;
                yield return PlayStory(StoryScript.ChapterKey(number, "clear"));
                if (ResourceManager.Exists && number >= ResourceManager.Instance.ChapterCount)
                {
                    yield return PlayStory("ending");
                }
            }

            GameManager.Instance.ReportBattleWon(_stats, _hero.Hp);
        }

        private IEnumerator Defeat()
        {
            Turns.EndBattle();
            UpdateBoardInput();
            _stats.Turns = Turns.TurnNumber;
            _hud.HideTimer();
            PlaySfx(SfxId.Defeat);
            EffectManager.Instance.HitPause(0.15f);
            EffectManager.Instance.Flash(new Color(0.25f, 0f, 0.05f, 0.6f), 1.2f);
            _hud.ShowBanner(Loc.Get("gameover.title"));
            _activeEnemyView.PlayVictory();
            yield return _heroView.PlayDefeat();
            yield return new WaitForSeconds(_endDelay);
            GameManager.Instance.ReportBattleLost(_stats);
        }

        // ---------------- Companions ----------------

        public void UseSkill(int index)
        {
            if (!_ready || _acting || Paused || !Turns.PlayerCanAct || Board.IsBusy || index < 0 || index >= _companions.Count)
            {
                return;
            }

            SkillData skill = _companions[index].Skill;
            if (skill == null || _cooldowns[index] > 0)
            {
                return;
            }

            StartCoroutine(SkillRoutine(index, skill));
        }

        private IEnumerator SkillRoutine(int index, SkillData skill)
        {
            _acting = true;
            Board.CancelSelection();
            UpdateBoardInput();
            _cooldowns[index] = skill.Cooldown;

            CharacterData companion = _companions[index];
            Vector3 heroPosition = _heroView.Rect.position;
            PlaySfx(SfxId.Skill);
            _hud.ShowBanner(Loc.Format("skill.used", companion.DisplayName, Loc.Get(skill.NameKey)));
            if (_skillButtons[index] != null)
            {
                StartCoroutine(AnimationManager.Instance.Pop(_skillButtons[index].transform, 1.2f, 0.35f));
            }

            EffectManager.Instance.Burst(heroPosition, skill.EffectColor, 360f);
            yield return _heroView.PlayBuff(skill.EffectColor);

            switch (skill.Effect)
            {
                case SkillEffect.WildRoar:
                    Board.ApplyModifier(TileModifier.Amber, Mathf.Max(1, Mathf.RoundToInt(skill.Power)));
                    break;

                case SkillEffect.ShiftCompass:
                    yield return Board.Reroll(Mathf.Max(0, Mathf.RoundToInt(skill.Power)));
                    break;

                case SkillEffect.HeartyFeast:
                {
                    float share = skill.Item != null && skill.Item.Effect == ItemEffect.HealPercent ? skill.Item.Amount : skill.Power;
                    int healed = _hero.Heal(DamageCalculator.RoundHalfAway(_hero.MaxHp * share));
                    PlaySfx(SfxId.Heal);
                    EffectManager.Instance.SpawnText(heroPosition, "+" + healed, EffectManager.HealColor, 1.2f);
                    break;
                }

                case SkillEffect.PrismCleanse:
                {
                    int cleansed = Board.Cleanse() + _hero.Statuses.RemoveDebuffs();
                    _hero.NotifyChanged();
                    if (cleansed == 0)
                    {
                        _cooldowns[index] = 0;
                        _hud.ShowMessage(Loc.Get("skill.noeffect"));
                    }

                    break;
                }

                case SkillEffect.PressurePoint:
                    _enemy.Statuses.Add(StatusType.Stun, Mathf.Max(1, Mathf.RoundToInt(skill.Power)));
                    _hero.Statuses.Add(StatusType.DefenceUp, Mathf.Max(1, skill.Duration));
                    _enemy.NotifyChanged();
                    _hero.NotifyChanged();
                    EffectManager.Instance.SpawnText(_activeEnemyView.Rect.position, Loc.Get("battle.stunned"), EffectManager.InfoColor, 1.1f);
                    yield return _activeEnemyView.PlayHit();
                    break;
            }

            _acting = false;
            RefreshAll();
            UpdateBoardInput();
        }

        public void SetGuardian(int index)
        {
            if (!_ready || _acting || Paused || !Turns.PlayerCanAct || index == _guardianIndex || index < 0 || index >= _companions.Count)
            {
                return;
            }

            if (_swapUsed)
            {
                _hud.ShowMessage(Loc.Get("battle.guardian.used"));
                return;
            }

            _swapUsed = true;
            _guardianIndex = index;
            CharacterData guardian = Guardian;
            _guardianView.Setup(guardian.Sprite, 1f, guardian.Animator);
            _guardianView.StartIdle();
            StartCoroutine(AnimationManager.Instance.SlideIn(_guardianView.Rect, new Vector2(-200f, 0f), 0.35f));
            _hud.SetGuardian(guardian.DisplayName);
            _hud.ShowMessage(Loc.Format("battle.guardian.swapped", guardian.DisplayName));
            PlaySfx(SfxId.Click);
            RefreshAll();

            // The word preview depends on the Guardian.
            if (!Board.Selection.IsEmpty)
            {
                OnSelectionChanged(Board.Selection);
            }
        }

        // ---------------- Refresh ----------------

        private void RefreshAll()
        {
            RefreshCombatants();
            RefreshSkills();
        }

        private void RefreshCombatants()
        {
            if (_hero == null || _enemy == null)
            {
                return;
            }

            _heroHp.Set(_hero.Hp, _hero.MaxHp);
            _enemyHp.Set(_enemy.Hp, _enemy.MaxHp);
            _hud.SetStatuses(_hero.Statuses.Describe(), _enemy.Statuses.Describe());

            if (_enemyData.Seals > 0)
            {
                float perSeal = _enemy.MaxHp / (float)_enemyData.Seals;
                _activeEnemyView.SetSeals(Mathf.CeilToInt(_enemy.Hp / perSeal), _enemyData.Seals);
            }

            if (_intent != null)
            {
                if (_enemy.Statuses.Has(StatusType.Stun))
                {
                    _hud.SetIntent(Loc.Get("intent.stunned"), false);
                }
                else
                {
                    bool dangerous = _intent.Type == EnemyActionType.HeavyAttack || ((_intent.Type == EnemyActionType.Attack || _intent.Type == EnemyActionType.Drain) && _intent.Amount >= _hero.Hp);
                    _hud.SetIntent(_intent.Describe(), dangerous);
                }
            }
        }

        private void RefreshSkills()
        {
            bool canAct = _ready && !Paused && !_acting && Turns != null && Turns.PlayerCanAct;
            for (int i = 0; i < _skillButtons.Length && i < _companions.Count; i++)
            {
                SkillButton button = _skillButtons[i];
                if (button == null)
                {
                    continue;
                }

                SkillData skill = _companions[i].Skill;
                button.Refresh(_cooldowns[i], skill != null ? skill.Cooldown : 1, canAct, i == _guardianIndex, !_swapUsed);
            }
        }

        private static void PlaySfx(SfxId id, float pitch = 1f)
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(id, pitch);
            }
        }
    }
}

using Lexoria.Battle;
using Lexoria.Save;
using Lexoria.Utilities;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// Game flow: which chapter and battle is being played, HP carried between
    /// battles, and every scene-to-scene decision (win, lose, retry, menus).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-1000)]
    public sealed class GameManager : ManagerBase<GameManager>
    {
        [Tooltip("Frame rate cap on devices that honour it.")]
        [SerializeField] private int _targetFrameRate = 60;

        public BattleSession Session { get; private set; }

        /// <summary>Scene the Settings screen returns to.</summary>
        public string SettingsReturnScene { get; private set; } = SceneNames.MainMenu;

        protected override void OnInitialize()
        {
            Application.targetFrameRate = _targetFrameRate;
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        public ChapterData CurrentChapter => Session != null && ResourceManager.Exists ? ResourceManager.Instance.GetChapter(Session.ChapterIndex) : null;

        public BattleData CurrentBattle
        {
            get
            {
                ChapterData chapter = CurrentChapter;
                if (chapter == null || chapter.Battles.Count == 0)
                {
                    return null;
                }

                int index = Mathf.Clamp(Session.BattleIndex, 0, chapter.Battles.Count - 1);
                return chapter.Battles[index];
            }
        }

        /// <summary>The hero's max HP at the current level (100, +10 per level).</summary>
        public int HeroMaxHp => SaveManager.Exists ? Progression.MaxHp(SaveManager.Instance.Data.Exp) : Progression.BaseHp;

        /// <summary>True when a chapter run was saved and can be continued from the main menu.</summary>
        public bool HasSavedRun => SaveManager.Exists && SaveManager.Instance.Data.HasRun;

        /// <summary>Makes sure a session exists (the Battle scene can be played directly in the Editor).</summary>
        public BattleSession EnsureSession()
        {
            if (Session == null)
            {
                Session = new BattleSession(0, HeroMaxHp);
            }

            return Session;
        }

        // ---------------- Navigation ----------------

        public void GoToMainMenu()
        {
            Session = null;
            SceneManager.Instance.LoadScene(SceneNames.MainMenu);
        }

        public void GoToChapterSelect()
        {
            Session = null;
            SceneManager.Instance.LoadScene(SceneNames.ChapterSelect);
        }

        public void OpenSettings()
        {
            string current = SceneManager.Instance.CurrentScene;
            SettingsReturnScene = current == SceneNames.Settings ? SceneNames.MainMenu : current;
            SceneManager.Instance.LoadScene(SceneNames.Settings);
        }

        public void CloseSettings()
        {
            SceneManager.Instance.LoadScene(SettingsReturnScene);
        }

        public void OpenDictionary()
        {
            SceneManager.Instance.LoadScene(SceneNames.Dictionary);
        }

        public void OpenCredits()
        {
            SceneManager.Instance.LoadScene(SceneNames.Credits);
        }

        public void QuitGame()
        {
            if (SaveManager.Exists)
            {
                SaveManager.Instance.Save();
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------------- Chapter flow ----------------

        /// <summary>
        /// Main menu Play: a brand-new save goes straight into the prologue and
        /// Chapter 1 (with the tutorial); later the chapter map opens.
        /// </summary>
        public void Play()
        {
            SaveData data = SaveManager.Instance.Data;
            if (!data.PrologueSeen && !SaveManager.Instance.IsChapterCleared(1))
            {
                StartChapter(0);
                return;
            }

            GoToChapterSelect();
        }

        public void StartChapter(int chapterIndex)
        {
            ChapterData chapter = ResourceManager.Instance.GetChapter(chapterIndex);
            if (chapter == null || !SaveManager.Instance.IsChapterUnlocked(chapter.Number))
            {
                return;
            }

            Session = new BattleSession(chapterIndex, HeroMaxHp);
            WriteCheckpoint();
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        /// <summary>Main menu Continue: resumes the saved chapter run at its next battle.</summary>
        public void ContinueRun()
        {
            SaveData data = SaveManager.Instance.Data;
            ChapterData chapter = ResourceManager.Instance.GetChapter(data.RunChapter);
            if (!data.HasRun || chapter == null)
            {
                GoToChapterSelect();
                return;
            }

            Session = new BattleSession(data.RunChapter, HeroMaxHp)
            {
                BattleIndex = Mathf.Clamp(data.RunBattle, 0, chapter.Battles.Count - 1)
            };
            Session.HeroHp = Mathf.Clamp(data.RunHeroHp, 1, HeroMaxHp);
            Session.HeroHpAtBattleStart = Session.HeroHp;
            foreach (string key in data.RunStory)
            {
                Session.StoryShown.Add(key);
            }

            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        /// <summary>Saves the run so the next battle can be continued after quitting.</summary>
        private void WriteCheckpoint()
        {
            if (Session == null || !SaveManager.Exists)
            {
                return;
            }

            SaveData data = SaveManager.Instance.Data;
            data.HasRun = true;
            data.RunChapter = Session.ChapterIndex;
            data.RunBattle = Session.BattleIndex;
            data.RunHeroHp = Session.HeroHp;
            data.RunStory.Clear();
            data.RunStory.AddRange(Session.StoryShown);
            SaveManager.Instance.Save();
        }

        /// <summary>Called by the BattleManager when the enemy falls.</summary>
        public void ReportBattleWon(BattleStats stats, int heroHp)
        {
            BattleSession session = EnsureSession();
            ChapterData chapter = CurrentChapter;
            SaveData data = SaveManager.Instance.Data;
            BattleData battle = CurrentBattle;
            bool boss = battle != null && battle.Enemy != null && battle.Enemy.IsBoss;

            session.LastStats = stats;
            session.LastHealAmount = 0;
            session.UnlockedNewChapter = false;
            session.ChapterCompleted = chapter == null || session.BattleIndex >= chapter.Battles.Count - 1;

            int levelBefore = Progression.Level(data.Exp);
            session.LastExp = Progression.ExpForWin(stats, boss);
            data.Exp += session.LastExp;
            session.LeveledUp = Progression.Level(data.Exp) > levelBefore;
            int maxHp = HeroMaxHp;
            // A level-up raises max HP; the new points are added to the current HP too.
            session.HeroHp = Mathf.Min(maxHp, heroHp + (session.LeveledUp ? Progression.HpPerLevel * (Progression.Level(data.Exp) - levelBefore) : 0));

            if (chapter != null)
            {
                SaveManager.Instance.RecordBestDamage(chapter.Number, stats.BestDamage);
            }

            LogBattle(stats, true, session.HeroHp);

            if (session.ChapterCompleted)
            {
                data.HasRun = false;
                if (chapter != null)
                {
                    session.FinalChapterCleared = chapter.Number >= ResourceManager.Instance.ChapterCount;
                    if (session.FinalChapterCleared)
                    {
                        data.GameCompleted = true;
                    }

                    session.UnlockedNewChapter = SaveManager.Instance.CompleteChapter(chapter.Number, stats.BestDamage);
                }

                SaveManager.Instance.Save();
            }
            else
            {
                int heal = DamageCalculator.RoundHalfAway(maxHp * (chapter != null ? chapter.HealOnWin : 0.2f));
                int before = session.HeroHp;
                session.HeroHp = Mathf.Min(maxHp, session.HeroHp + heal);
                session.LastHealAmount = session.HeroHp - before;
                session.BattleIndex++;
                WriteCheckpoint();
                session.BattleIndex--;
            }

            Achievements.CheckAndAnnounce();
            SaveManager.Instance.Save();
            SceneManager.Instance.LoadScene(SceneNames.Victory);
        }

        /// <summary>Appends the battle to the local analytics log (see <see cref="AnalyticsLog"/>).</summary>
        private void LogBattle(BattleStats stats, bool won, int heroHp)
        {
            BattleSession session = Session;
            ChapterData chapter = CurrentChapter;
            BattleData battle = CurrentBattle;
            SaveData data = SaveManager.Instance.Data;
            AnalyticsLog.LogBattle(
                chapter != null ? chapter.Number : 0,
                session != null ? session.BattleIndex + 1 : 0,
                battle != null && battle.Enemy != null ? battle.Enemy.DisplayName : string.Empty,
                won,
                stats != null ? stats.Turns : 0,
                stats != null ? stats.WordsCast : 0,
                stats != null ? stats.TotalDamage : 0,
                stats != null ? stats.BestWord : string.Empty,
                heroHp,
                HeroMaxHp,
                Progression.Level(data.Exp),
                data.Settings.RelaxedMode);
        }

        /// <summary>Called by the BattleManager when the hero falls.</summary>
        public void ReportBattleLost(BattleStats stats)
        {
            EnsureSession().LastStats = stats;
            LogBattle(stats, false, 0);
            SaveManager.Instance.Save();
            SceneManager.Instance.LoadScene(SceneNames.GameOver);
        }

        public void ContinueAfterVictory()
        {
            if (Session == null || Session.ChapterCompleted)
            {
                if (Session != null && Session.FinalChapterCleared)
                {
                    OpenCredits();
                    return;
                }

                GoToChapterSelect();
                return;
            }

            Session.BattleIndex++;
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        /// <summary>Game Over retry: same battle, with the HP it began with (at least half of max HP).</summary>
        public void RetryBattle()
        {
            BattleSession session = EnsureSession();
            int maxHp = HeroMaxHp;
            session.HeroHp = Mathf.Clamp(Mathf.Max(session.HeroHpAtBattleStart, Mathf.CeilToInt(maxHp * RetryHpShare)), 1, maxHp);
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        private const float RetryHpShare = 0.5f;

        /// <summary>Pause-menu restart: same battle, HP as it was when the battle began.</summary>
        public void RestartBattle()
        {
            BattleSession session = EnsureSession();
            session.HeroHp = session.HeroHpAtBattleStart;
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }
    }
}

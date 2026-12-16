using Lexoria.Battle;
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

        /// <summary>Makes sure a session exists (the Battle scene can be played directly in the Editor).</summary>
        public BattleSession EnsureSession()
        {
            if (Session == null)
            {
                Session = new BattleSession(0, ResourceManager.Instance.Hero.MaxHp);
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

        public void StartChapter(int chapterIndex)
        {
            ChapterData chapter = ResourceManager.Instance.GetChapter(chapterIndex);
            if (chapter == null || !SaveManager.Instance.IsChapterUnlocked(chapter.Number))
            {
                return;
            }

            Session = new BattleSession(chapterIndex, ResourceManager.Instance.Hero.MaxHp);
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        /// <summary>Called by the BattleManager when the enemy falls.</summary>
        public void ReportBattleWon(BattleStats stats, int heroHp)
        {
            BattleSession session = EnsureSession();
            ChapterData chapter = CurrentChapter;
            session.LastStats = stats;
            session.HeroHp = heroHp;
            session.LastHealAmount = 0;
            session.UnlockedNewChapter = false;
            session.ChapterCompleted = chapter == null || session.BattleIndex >= chapter.Battles.Count - 1;

            if (chapter != null)
            {
                SaveManager.Instance.RecordBestDamage(chapter.Number, stats.BestDamage);
            }

            if (session.ChapterCompleted)
            {
                if (chapter != null)
                {
                    session.UnlockedNewChapter = SaveManager.Instance.CompleteChapter(chapter.Number, stats.BestDamage);
                }
            }
            else
            {
                int maxHp = ResourceManager.Instance.Hero.MaxHp;
                int heal = DamageCalculator.RoundHalfAway(maxHp * (chapter != null ? chapter.HealOnWin : 0.2f));
                int before = session.HeroHp;
                session.HeroHp = Mathf.Min(maxHp, session.HeroHp + heal);
                session.LastHealAmount = session.HeroHp - before;
                SaveManager.Instance.Save();
            }

            SceneManager.Instance.LoadScene(SceneNames.Victory);
        }

        /// <summary>Called by the BattleManager when the hero falls.</summary>
        public void ReportBattleLost(BattleStats stats)
        {
            EnsureSession().LastStats = stats;
            SceneManager.Instance.LoadScene(SceneNames.GameOver);
        }

        public void ContinueAfterVictory()
        {
            if (Session == null || Session.ChapterCompleted)
            {
                GoToChapterSelect();
                return;
            }

            Session.BattleIndex++;
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        /// <summary>Game Over retry: same battle, full HP.</summary>
        public void RetryBattle()
        {
            BattleSession session = EnsureSession();
            session.HeroHp = ResourceManager.Instance.Hero.MaxHp;
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }

        /// <summary>Pause-menu restart: same battle, HP as it was when the battle began.</summary>
        public void RestartBattle()
        {
            BattleSession session = EnsureSession();
            session.HeroHp = session.HeroHpAtBattleStart;
            SceneManager.Instance.LoadScene(SceneNames.Battle);
        }
    }
}

using System;

namespace Lexoria.Battle
{
    /// <summary>Numbers shown on the Victory and Game Over screens.</summary>
    [Serializable]
    public sealed class BattleStats
    {
        public int Turns;
        public int WordsCast;
        public string BestWord = string.Empty;
        public int BestDamage;
        public int TotalDamage;
        public string EnemyName = string.Empty;

        public void RecordWord(string word, int damage)
        {
            WordsCast++;
            TotalDamage += damage;
            if (damage > BestDamage)
            {
                BestDamage = damage;
                BestWord = word.ToUpperInvariant();
            }
        }
    }

    /// <summary>
    /// The chapter run in progress: which battle is next and how much HP the
    /// hero carries into it. Lives on the GameManager between scenes.
    /// </summary>
    [Serializable]
    public sealed class BattleSession
    {
        public int ChapterIndex;
        public int BattleIndex;
        public int HeroHp;
        public int HeroHpAtBattleStart;
        public BattleStats LastStats = new BattleStats();
        public int LastHealAmount;
        public bool ChapterCompleted;
        public bool UnlockedNewChapter;
        public int LastExp;
        public bool LeveledUp;
        public bool FinalChapterCleared;

        /// <summary>True until the How to Play guide has been offered in this run (new or continued).</summary>
        public bool GuidePending = true;

        /// <summary>Story scenes already shown in this run (retries do not replay them).</summary>
        public readonly System.Collections.Generic.HashSet<string> StoryShown = new System.Collections.Generic.HashSet<string>();

        public BattleSession(int chapterIndex, int heroMaxHp)
        {
            ChapterIndex = chapterIndex;
            BattleIndex = 0;
            HeroHp = heroMaxHp;
            HeroHpAtBattleStart = heroMaxHp;
        }
    }
}

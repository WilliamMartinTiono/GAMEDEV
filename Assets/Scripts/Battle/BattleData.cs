using UnityEngine;

namespace Lexoria.Battle
{
    /// <summary>One fight inside a chapter.</summary>
    [CreateAssetMenu(fileName = "Battle_", menuName = "Lexoria/Battle Data", order = 5)]
    public sealed class BattleData : ScriptableObject
    {
        [SerializeField] private EnemyData _enemy;

        [Tooltip("Optional: overrides the chapter background for this fight.")]
        [SerializeField] private Sprite _backgroundOverride;

        [Tooltip("0 = random board every time. Any other value gives a fixed opening board.")]
        [SerializeField] private int _boardSeed;

        public EnemyData Enemy => _enemy;
        public Sprite BackgroundOverride => _backgroundOverride;
        public int BoardSeed => _boardSeed;
        public bool IsBoss => _enemy != null && _enemy.IsBoss;

#if UNITY_EDITOR
        public void EditorSetup(EnemyData enemy, Sprite backgroundOverride, int boardSeed)
        {
            _enemy = enemy;
            _backgroundOverride = backgroundOverride;
            _boardSeed = boardSeed;
        }
#endif
    }
}

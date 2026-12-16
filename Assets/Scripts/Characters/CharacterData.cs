using Lexoria.Puzzle;
using UnityEngine;

namespace Lexoria.Characters
{
    /// <summary>What a Guardian adds when a word of its category is cast.</summary>
    public enum GuardianBonus
    {
        None = 0,
        Pounce = 1,
        Dodge = 2,
        Heal = 3,
        Shield = 4,
        Critical = 5,

        /// <summary>The word ignores the enemy's armour completely.</summary>
        Pierce = 6,

        /// <summary>Grants Ward: enemy damage is reduced by 20% for two turns.</summary>
        Ward = 7
    }

    /// <summary>The hero (Lexi) or one of the five companions.</summary>
    [CreateAssetMenu(fileName = "Character_", menuName = "Lexoria/Character Data", order = 1)]
    public sealed class CharacterData : ScriptableObject
    {
        [SerializeField] private string _displayName = "Character";
        [SerializeField] private Sprite _sprite;

        [Tooltip("Optional sprite-sheet animation (Lexoria > Build Animations fills this in).")]
        [SerializeField] private RuntimeAnimatorController _animator;
        [SerializeField] private bool _isHero;

        [Min(1)]
        [SerializeField] private int _maxHp = 100;

        [Header("Guardian")]
        [SerializeField] private WordCategory _guardianCategory;
        [SerializeField] private GuardianBonus _guardianBonus;

        [Tooltip("Pounce: share of final damage. Heal/Shield: points. Dodge/Critical: unused.")]
        [SerializeField] private float _guardianAmount;

        [Header("Skill")]
        [SerializeField] private SkillData _skill;

        [SerializeField] private Color _accent = Color.white;

        public string DisplayName => _displayName;
        public Sprite Sprite => _sprite;
        public RuntimeAnimatorController Animator => _animator;
        public bool IsHero => _isHero;
        public int MaxHp => _maxHp;
        public WordCategory GuardianCategory => _guardianCategory;
        public GuardianBonus GuardianBonus => _guardianBonus;
        public float GuardianAmount => _guardianAmount;
        public SkillData Skill => _skill;
        public Color Accent => _accent;

#if UNITY_EDITOR
        public void EditorSetup(string displayName, Sprite sprite, bool isHero, int maxHp, WordCategory category, GuardianBonus bonus, float amount, SkillData skill, Color accent)
        {
            _displayName = displayName;
            _sprite = sprite;
            _isHero = isHero;
            _maxHp = maxHp;
            _guardianCategory = category;
            _guardianBonus = bonus;
            _guardianAmount = amount;
            _skill = skill;
            _accent = accent;
        }
#endif
    }
}

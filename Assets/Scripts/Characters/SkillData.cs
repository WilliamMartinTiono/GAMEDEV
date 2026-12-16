using UnityEngine;

namespace Lexoria.Characters
{
    public enum SkillEffect
    {
        WildRoar = 0,
        ShiftCompass = 1,
        HeartyFeast = 2,
        PrismCleanse = 3,
        PressurePoint = 4
    }

    /// <summary>A companion's active skill. Using a skill is a free action.</summary>
    [CreateAssetMenu(fileName = "Skill_", menuName = "Lexoria/Skill Data", order = 2)]
    public sealed class SkillData : ScriptableObject
    {
        [SerializeField] private string _nameKey = "skill.";
        [SerializeField] private string _descriptionKey = "skill..desc";
        [SerializeField] private SkillEffect _effect;

        [Tooltip("Turns before the skill can be used again.")]
        [Min(1)]
        [SerializeField] private int _cooldown = 4;

        [Tooltip("Cooldown at the start of each battle.")]
        [Min(0)]
        [SerializeField] private int _startingCooldown = 1;

        [Tooltip("Effect strength: tiles converted, extra vowels, stun turns...")]
        [SerializeField] private float _power = 1f;

        [Tooltip("Status duration in turns, where the effect applies one.")]
        [Min(0)]
        [SerializeField] private int _duration;

        [Tooltip("Item the skill produces (Warm Soup, Amber gem). Optional.")]
        [SerializeField] private ItemData _item;

        [SerializeField] private Color _effectColor = Color.white;

        public string NameKey => _nameKey;
        public string DescriptionKey => _descriptionKey;
        public SkillEffect Effect => _effect;
        public int Cooldown => _cooldown;
        public int StartingCooldown => _startingCooldown;
        public float Power => _power;
        public int Duration => _duration;
        public ItemData Item => _item;
        public Color EffectColor => _effectColor;

#if UNITY_EDITOR
        public void EditorSetup(string nameKey, SkillEffect effect, int cooldown, int startingCooldown, float power, int duration, ItemData item, Color color)
        {
            _nameKey = nameKey;
            _descriptionKey = nameKey + ".desc";
            _effect = effect;
            _cooldown = cooldown;
            _startingCooldown = startingCooldown;
            _power = power;
            _duration = duration;
            _item = item;
            _effectColor = color;
        }
#endif
    }
}

using UnityEngine;

namespace Lexoria.Characters
{
    public enum ItemEffect
    {
        HealPercent = 0,
        DamageBonus = 1
    }

    /// <summary>Consumable produced by skills (Warm Soup, Amber gem).</summary>
    [CreateAssetMenu(fileName = "Item_", menuName = "Lexoria/Item Data", order = 3)]
    public sealed class ItemData : ScriptableObject
    {
        [SerializeField] private string _displayName = "Item";
        [TextArea]
        [SerializeField] private string _description = string.Empty;
        [SerializeField] private ItemEffect _effect;

        [Tooltip("HealPercent: 0.25 = 25% max HP. DamageBonus: 0.25 = +25% word damage.")]
        [SerializeField] private float _amount = 0.25f;

        [SerializeField] private Color _tint = Color.white;

        public string DisplayName => _displayName;
        public string Description => _description;
        public ItemEffect Effect => _effect;
        public float Amount => _amount;
        public Color Tint => _tint;

#if UNITY_EDITOR
        public void EditorSetup(string displayName, string description, ItemEffect effect, float amount, Color tint)
        {
            _displayName = displayName;
            _description = description;
            _effect = effect;
            _amount = amount;
            _tint = tint;
        }
#endif
    }
}

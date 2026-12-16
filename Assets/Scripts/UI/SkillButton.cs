using System;
using Lexoria.Characters;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// One companion in the skill bar: tap the portrait to use the skill,
    /// tap the small star to make that companion the Guardian.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SkillButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _frame;
        [SerializeField] private Image _portrait;
        [SerializeField] private Image _cooldownOverlay;
        [SerializeField] private Text _cooldownLabel;
        [SerializeField] private Text _nameLabel;
        [SerializeField] private Button _guardianButton;
        [SerializeField] private Image _guardianMarker;
        [SerializeField] private Color _readyColor = new Color(0.96f, 0.80f, 0.35f, 1f);
        [SerializeField] private Color _idleColor = new Color(0.25f, 0.22f, 0.30f, 1f);

        public CharacterData Companion { get; private set; }

        public void Bind(CharacterData companion, Action onSkill, Action onGuardian)
        {
            Companion = companion;
            if (_portrait != null)
            {
                _portrait.sprite = companion.Sprite;
                _portrait.preserveAspect = true;
            }

            if (_nameLabel != null)
            {
                _nameLabel.text = companion.Skill != null ? Loc.Get(companion.Skill.NameKey) : companion.DisplayName;
            }

            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => onSkill?.Invoke());
            if (_guardianButton != null)
            {
                _guardianButton.onClick.RemoveAllListeners();
                _guardianButton.onClick.AddListener(() => onGuardian?.Invoke());
            }
        }

        public void Refresh(int cooldown, int maxCooldown, bool canAct, bool isGuardian, bool canSwap)
        {
            bool ready = cooldown <= 0;
            _button.interactable = canAct && ready;
            if (_cooldownOverlay != null)
            {
                _cooldownOverlay.fillAmount = ready ? 0f : Mathf.Clamp01(cooldown / (float)Mathf.Max(1, maxCooldown));
            }

            if (_cooldownLabel != null)
            {
                _cooldownLabel.text = ready ? string.Empty : cooldown.ToString();
            }

            if (_frame != null)
            {
                _frame.color = ready ? _readyColor : _idleColor;
            }

            if (_guardianMarker != null)
            {
                _guardianMarker.color = isGuardian ? new Color(1f, 0.85f, 0.3f, 1f) : new Color(1f, 1f, 1f, 0.25f);
            }

            if (_guardianButton != null)
            {
                _guardianButton.interactable = canAct && canSwap && !isGuardian;
            }
        }

        public void RefreshLanguage()
        {
            if (Companion != null && _nameLabel != null && Companion.Skill != null)
            {
                _nameLabel.text = Loc.Get(Companion.Skill.NameKey);
            }
        }
    }
}

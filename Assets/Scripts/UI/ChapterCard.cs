using System;
using Lexoria.Battle;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>One chapter in Chapter Select: art, number, title, lock and cleared state.</summary>
    [DisallowMultipleComponent]
    public sealed class ChapterCard : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _thumbnail;
        [SerializeField] private Image _bossImage;
        [SerializeField] private Text _numberLabel;
        [SerializeField] private Text _titleLabel;
        [SerializeField] private Text _statusLabel;
        [SerializeField] private GameObject _lockOverlay;

        public void Bind(ChapterData chapter, bool unlocked, bool cleared, Action onClick)
        {
            if (_thumbnail != null)
            {
                _thumbnail.sprite = chapter.Background;
                _thumbnail.color = unlocked ? Color.white : new Color(0.35f, 0.35f, 0.4f, 1f);
            }

            if (_bossImage != null)
            {
                _bossImage.sprite = chapter.Boss != null ? chapter.Boss.Sprite : null;
                _bossImage.enabled = _bossImage.sprite != null;
                _bossImage.color = unlocked ? Color.white : new Color(0f, 0f, 0f, 0.85f);
                _bossImage.preserveAspect = true;
            }

            if (_numberLabel != null)
            {
                _numberLabel.text = Loc.Format("chapters.chapter", chapter.Number);
            }

            if (_titleLabel != null)
            {
                _titleLabel.text = Loc.Get(chapter.TitleKey);
            }

            if (_statusLabel != null)
            {
                _statusLabel.text = !unlocked ? Loc.Get("chapters.locked") : cleared ? Loc.Get("chapters.cleared") : string.Empty;
            }

            if (_lockOverlay != null)
            {
                _lockOverlay.SetActive(!unlocked);
            }

            _button.interactable = unlocked;
            _button.onClick.RemoveAllListeners();
            if (unlocked)
            {
                _button.onClick.AddListener(() => onClick?.Invoke());
            }
        }
    }
}

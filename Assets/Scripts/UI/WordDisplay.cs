using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Live view of the word being dragged, with validity and damage preview.</summary>
    [DisallowMultipleComponent]
    public sealed class WordDisplay : MonoBehaviour
    {
        public enum WordState
        {
            Empty = 0,
            Building = 1,
            Valid = 2,
            Invalid = 3
        }

        [SerializeField] private Image _panel;
        [SerializeField] private Text _wordLabel;
        [SerializeField] private Text _infoLabel;
        [SerializeField] private Text _categoryLabel;
        [SerializeField] private Color _neutralColor = new Color(0.08f, 0.07f, 0.12f, 0.78f);
        [SerializeField] private Color _validColor = new Color(0.10f, 0.42f, 0.38f, 0.9f);
        [SerializeField] private Color _invalidColor = new Color(0.45f, 0.12f, 0.10f, 0.9f);

        private void OnEnable()
        {
            Loc.LanguageChanged += ShowHint;
            ShowHint();
        }

        private void OnDisable()
        {
            Loc.LanguageChanged -= ShowHint;
        }

        public void ShowHint()
        {
            Show(string.Empty, WordState.Empty, Loc.Get("battle.word.hint"), string.Empty);
        }

        public void Show(string word, WordState state, string info, string category)
        {
            if (_wordLabel != null)
            {
                _wordLabel.text = string.IsNullOrEmpty(word) ? "..." : word.ToUpperInvariant();
            }

            if (_infoLabel != null)
            {
                _infoLabel.text = info ?? string.Empty;
            }

            if (_categoryLabel != null)
            {
                _categoryLabel.text = category ?? string.Empty;
                _categoryLabel.gameObject.SetActive(!string.IsNullOrEmpty(category));
            }

            if (_panel != null)
            {
                _panel.color = state == WordState.Valid ? _validColor : state == WordState.Invalid ? _invalidColor : _neutralColor;
            }
        }
    }
}

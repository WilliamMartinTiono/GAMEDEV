using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Utilities
{
    /// <summary>Keeps a static UI label in the current language.</summary>
    [RequireComponent(typeof(Text))]
    [DisallowMultipleComponent]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string _key = string.Empty;

        private Text _text;

        public string Key
        {
            get => _key;
            set
            {
                _key = value;
                Refresh();
            }
        }

        private void Awake()
        {
            _text = GetComponent<Text>();
        }

        private void OnEnable()
        {
            Loc.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            Loc.LanguageChanged -= Refresh;
        }

        public void Refresh()
        {
            if (_text == null)
            {
                _text = GetComponent<Text>();
            }

            if (_text != null && !string.IsNullOrEmpty(_key))
            {
                _text.text = Loc.Get(_key);
            }
        }
    }
}

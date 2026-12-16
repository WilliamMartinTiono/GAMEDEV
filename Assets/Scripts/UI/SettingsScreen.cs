using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Music and SFX volume, language, progress reset.</summary>
    [DisallowMultipleComponent]
    public sealed class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Text _musicValue;
        [SerializeField] private Text _sfxValue;
        [SerializeField] private Button _languageButton;
        [SerializeField] private Text _languageValue;
        [SerializeField] private Button _resetButton;
        [SerializeField] private Button _backButton;

        private void Start()
        {
            SaveManager save = SaveManager.Instance;
            _musicSlider.SetValueWithoutNotify(save.Data.Settings.MusicVolume);
            _sfxSlider.SetValueWithoutNotify(save.Data.Settings.SfxVolume);
            UpdateLabels();

            _musicSlider.onValueChanged.AddListener(value =>
            {
                save.SetMusicVolume(value);
                UpdateLabels();
            });
            _sfxSlider.onValueChanged.AddListener(value =>
            {
                save.SetSfxVolume(value);
                UpdateLabels();
            });
            _languageButton.onClick.AddListener(() =>
            {
                GameLanguage next = Loc.Language == GameLanguage.English ? GameLanguage.Indonesian : GameLanguage.English;
                save.SetLanguage(next);
                UpdateLabels();
            });
            _resetButton.onClick.AddListener(() => UIManager.Instance.Confirm(Loc.Get("settings.reset.confirm"), () =>
            {
                save.ResetProgress();
                UIManager.Instance.ShowToast(Loc.Get("settings.reset.done"));
            }));
            _backButton.onClick.AddListener(() =>
            {
                save.Save();
                GameManager.Instance.CloseSettings();
            });
        }

        private void UpdateLabels()
        {
            if (_musicValue != null)
            {
                _musicValue.text = Mathf.RoundToInt(_musicSlider.value * 100f) + "%";
            }

            if (_sfxValue != null)
            {
                _sfxValue.text = Mathf.RoundToInt(_sfxSlider.value * 100f) + "%";
            }

            if (_languageValue != null)
            {
                _languageValue.text = Loc.Get("settings.language.value");
            }
        }
    }
}

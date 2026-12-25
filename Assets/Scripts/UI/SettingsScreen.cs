using Lexoria.Managers;
using Lexoria.Save;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>
    /// Volume, language, Relaxed Mode (no turn timer), the How to Play guide at start, story text size and speed,
    /// fullscreen, resolution, VSync and progress reset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Text _musicValue;
        [SerializeField] private Text _sfxValue;
        [SerializeField] private Button _languageButton;
        [SerializeField] private Text _languageValue;
        [SerializeField] private Button _relaxedButton;
        [SerializeField] private Text _relaxedValue;
        [SerializeField] private Button _textSizeButton;
        [SerializeField] private Text _textSizeValue;
        [SerializeField] private Button _textSpeedButton;
        [SerializeField] private Text _textSpeedValue;
        [SerializeField] private Button _fullscreenButton;
        [SerializeField] private Text _fullscreenValue;
        [SerializeField] private Button _resolutionButton;
        [SerializeField] private Text _resolutionValue;
        [SerializeField] private Button _vsyncButton;
        [SerializeField] private Text _vsyncValue;
        [SerializeField] private Button _guideButton;
        [SerializeField] private Text _guideValue;
        [SerializeField] private Button _resetButton;
        [SerializeField] private Button _backButton;

        private void Start()
        {
            SaveManager save = SaveManager.Instance;
            SettingsData settings = save.Data.Settings;
            _musicSlider.SetValueWithoutNotify(settings.MusicVolume);
            _sfxSlider.SetValueWithoutNotify(settings.SfxVolume);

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

            Hook(_relaxedButton, () => settings.RelaxedMode = !settings.RelaxedMode, false);
            Hook(_textSizeButton, () => settings.TextSize = (settings.TextSize + 1) % 3, false);
            Hook(_textSpeedButton, () => settings.TextSpeed = (settings.TextSpeed + 1) % 4, false);
            Hook(_fullscreenButton, () => settings.Fullscreen = !settings.Fullscreen, true);
            Hook(_resolutionButton, () =>
            {
                int count = DisplaySettings.AvailableSizes().Count;
                // -1 (native) -> 0 -> 1 ... -> back to native.
                settings.ResolutionIndex = settings.ResolutionIndex + 1 >= count ? -1 : settings.ResolutionIndex + 1;
            }, true);
            Hook(_vsyncButton, () => settings.VSync = !settings.VSync, true);
            Hook(_guideButton, () => settings.ShowGuide = !settings.ShowGuide, false);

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

            Loc.LanguageChanged += UpdateLabels;
            UpdateLabels();
        }

        private void OnDestroy()
        {
            Loc.LanguageChanged -= UpdateLabels;
        }

        private void Hook(Button button, System.Action change, bool display)
        {
            if (button == null)
            {
                return;
            }

            button.onClick.AddListener(() =>
            {
                change();
                SettingsData settings = SaveManager.Instance.Data.Settings;
                settings.Sanitize();
                if (display)
                {
                    DisplaySettings.Apply(settings);
                }

                SaveManager.Instance.NotifySettingsChanged();
                UpdateLabels();
            });
        }

        private void UpdateLabels()
        {
            SettingsData settings = SaveManager.Instance.Data.Settings;
            Set(_musicValue, Mathf.RoundToInt(_musicSlider.value * 100f) + "%");
            Set(_sfxValue, Mathf.RoundToInt(_sfxSlider.value * 100f) + "%");
            Set(_languageValue, Loc.Get("settings.language.value"));
            Set(_relaxedValue, OnOff(settings.RelaxedMode));
            Set(_textSizeValue, Loc.Get("settings.size." + settings.TextSize));
            Set(_textSpeedValue, Loc.Get("settings.speed." + settings.TextSpeed));
            Set(_fullscreenValue, OnOff(settings.Fullscreen));
            Set(_resolutionValue, DisplaySettings.SizeLabel(settings.ResolutionIndex));
            Set(_vsyncValue, OnOff(settings.VSync));
            Set(_guideValue, OnOff(settings.ShowGuide));
        }

        private static string OnOff(bool value)
        {
            return Loc.Get(value ? "settings.on" : "settings.off");
        }

        private static void Set(Text label, string text)
        {
            if (label != null)
            {
                label.text = text;
            }
        }
    }
}

using System;
using System.Collections;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Battle pause overlay: Resume, Restart Battle, Main Menu. Freezes time while open.</summary>
    [DisallowMultipleComponent]
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _menuButton;
        [SerializeField] private Button _howToButton;

        public bool IsOpen { get; private set; }

        public event Action<bool> PauseChanged;

        /// <summary>Raised by the How to Play button; the battle closes the menu and opens the guide.</summary>
        public event Action HowToPlayRequested;

        private void Awake()
        {
            _resumeButton.onClick.AddListener(Close);
            _restartButton.onClick.AddListener(OnRestart);
            _menuButton.onClick.AddListener(OnMenu);
            if (_howToButton != null)
            {
                _howToButton.onClick.AddListener(() => HowToPlayRequested?.Invoke());
            }
            _group.alpha = 0f;
            _group.interactable = false;
            _group.blocksRaycasts = false;
            gameObject.SetActive(false);
        }

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void Open()
        {
            if (IsOpen)
            {
                return;
            }

            IsOpen = true;
            gameObject.SetActive(true);
            Time.timeScale = 0f;
            _group.interactable = true;
            _group.blocksRaycasts = true;
            StartCoroutine(Tweens.Fade(_group, 1f, 0.15f));
            _panel.localScale = Vector3.one * 0.9f;
            StartCoroutine(Tweens.Scale(_panel, Vector3.one, 0.2f, Ease.OutBack, true));
            Click();
            PauseChanged?.Invoke(true);
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            Time.timeScale = 1f;
            Click();
            _group.interactable = false;
            _group.blocksRaycasts = false;
            StartCoroutine(CloseRoutine());
            PauseChanged?.Invoke(false);
        }

        private IEnumerator CloseRoutine()
        {
            yield return Tweens.Fade(_group, 0f, 0.12f);
            if (!IsOpen)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnRestart()
        {
            Click();
            UIManager.Instance.Confirm(Loc.Get("pause.restart.confirm"), () =>
            {
                Time.timeScale = 1f;
                GameManager.Instance.RestartBattle();
            });
        }

        private void OnMenu()
        {
            Click();
            UIManager.Instance.Confirm(Loc.Get("pause.menu.confirm"), () =>
            {
                Time.timeScale = 1f;
                GameManager.Instance.GoToMainMenu();
            });
        }

        private static void Click()
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(SfxId.Click);
            }
        }

        private void OnDestroy()
        {
            if (IsOpen)
            {
                Time.timeScale = 1f;
            }
        }
    }
}

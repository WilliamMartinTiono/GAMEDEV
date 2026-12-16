using System;
using System.Collections;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Modal message box with one or two buttons. Works while the game is paused.</summary>
    [DisallowMultipleComponent]
    public sealed class Popup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private Text _title;
        [SerializeField] private Text _message;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private Text _confirmLabel;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Text _cancelLabel;

        private Action _onConfirm;
        private Action _onCancel;
        private bool _closing;

        public void Show(string title, string message, string confirmLabel, Action onConfirm, string cancelLabel = null, Action onCancel = null)
        {
            _onConfirm = onConfirm;
            _onCancel = onCancel;
            _title.text = title ?? string.Empty;
            _title.gameObject.SetActive(!string.IsNullOrEmpty(title));
            _message.text = message ?? string.Empty;
            _confirmLabel.text = string.IsNullOrEmpty(confirmLabel) ? Loc.Get("common.ok") : confirmLabel;
            bool hasCancel = !string.IsNullOrEmpty(cancelLabel);
            _cancelButton.gameObject.SetActive(hasCancel);
            if (hasCancel)
            {
                _cancelLabel.text = cancelLabel;
            }

            _confirmButton.onClick.RemoveAllListeners();
            _confirmButton.onClick.AddListener(() => Close(true));
            _cancelButton.onClick.RemoveAllListeners();
            _cancelButton.onClick.AddListener(() => Close(false));
            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            _group.alpha = 0f;
            _panel.localScale = Vector3.one * 0.85f;
            StartCoroutine(Tweens.Fade(_group, 1f, 0.15f));
            yield return Tweens.Scale(_panel, Vector3.one, 0.25f, Ease.OutBack, true);
        }

        private void Close(bool confirmed)
        {
            if (_closing)
            {
                return;
            }

            _closing = true;
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(SfxId.Click);
            }

            StartCoroutine(CloseRoutine(confirmed));
        }

        private IEnumerator CloseRoutine(bool confirmed)
        {
            _group.interactable = false;
            yield return Tweens.Fade(_group, 0f, 0.12f);
            Action callback = confirmed ? _onConfirm : _onCancel;
            Destroy(gameObject);
            callback?.Invoke();
        }
    }
}

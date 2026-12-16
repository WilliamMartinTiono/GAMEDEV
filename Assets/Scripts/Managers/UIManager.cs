using System;
using System.Collections;
using Lexoria.UI;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.Managers
{
    /// <summary>
    /// Persistent overlay canvas: screen fades, modal popups and short toast
    /// messages that survive scene changes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UIManager : ManagerBase<UIManager>
    {
        [SerializeField] private CanvasGroup _fader;
        [SerializeField] private RectTransform _popupRoot;
        [SerializeField] private Popup _popupPrefab;
        [SerializeField] private CanvasGroup _toastGroup;
        [SerializeField] private Text _toastText;

        [Min(0.05f)]
        [SerializeField] private float _fadeDuration = 0.35f;

        private Coroutine _toastRoutine;

        public float FadeDuration => _fadeDuration;
        public bool IsPopupOpen => _popupRoot != null && _popupRoot.childCount > 0;

        protected override void OnInitialize()
        {
            if (_fader != null)
            {
                _fader.alpha = 1f;
                _fader.blocksRaycasts = true;
            }

            if (_toastGroup != null)
            {
                _toastGroup.alpha = 0f;
            }
        }

        public IEnumerator FadeOut()
        {
            if (_fader == null)
            {
                yield break;
            }

            _fader.blocksRaycasts = true;
            yield return Tweens.Fade(_fader, 1f, _fadeDuration);
        }

        public IEnumerator FadeIn()
        {
            if (_fader == null)
            {
                yield break;
            }

            yield return Tweens.Fade(_fader, 0f, _fadeDuration);
            _fader.blocksRaycasts = false;
        }

        public Popup ShowPopup(string title, string message, string confirmLabel, Action onConfirm, string cancelLabel = null, Action onCancel = null)
        {
            if (_popupPrefab == null || _popupRoot == null)
            {
                Debug.LogWarning("[Lexoria] UIManager has no popup prefab; running confirm action directly.");
                onConfirm?.Invoke();
                return null;
            }

            Popup popup = Instantiate(_popupPrefab, _popupRoot);
            popup.Show(title, message, confirmLabel, onConfirm, cancelLabel, onCancel);
            return popup;
        }

        public void Confirm(string message, Action onYes, Action onNo = null)
        {
            ShowPopup(string.Empty, message, Loc.Get("common.yes"), onYes, Loc.Get("common.no"), onNo);
        }

        public void ShowToast(string message, float seconds = 1.6f)
        {
            if (_toastGroup == null || _toastText == null)
            {
                return;
            }

            if (_toastRoutine != null)
            {
                StopCoroutine(_toastRoutine);
            }

            _toastRoutine = StartCoroutine(ToastRoutine(message, seconds));
        }

        private IEnumerator ToastRoutine(string message, float seconds)
        {
            _toastText.text = message;
            yield return Tweens.Fade(_toastGroup, 1f, 0.15f);
            yield return new WaitForSecondsRealtime(seconds);
            yield return Tweens.Fade(_toastGroup, 0f, 0.3f);
            _toastRoutine = null;
        }
    }
}

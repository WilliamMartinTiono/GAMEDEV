using Lexoria.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>Click sound and a small press squash for any uGUI Button.</summary>
    [RequireComponent(typeof(Button))]
    [DisallowMultipleComponent]
    public sealed class UIButtonSound : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private SfxId _sound = SfxId.Click;
        [SerializeField] private float _pressedScale = 0.95f;

        private Button _button;
        private Vector3 _baseScale = Vector3.one;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _baseScale = transform.localScale;
            _button.onClick.AddListener(Play);
        }

        private void Play()
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(_sound);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button.interactable)
            {
                transform.localScale = _baseScale * _pressedScale;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            transform.localScale = _baseScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transform.localScale = _baseScale;
        }
    }
}

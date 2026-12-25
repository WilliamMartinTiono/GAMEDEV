using UnityEngine;

namespace Lexoria.UI
{
    /// <summary>
    /// Keeps a full-screen UI root inside Screen.safeArea, so buttons never sit under a
    /// phone notch, rounded corners or a system bar. Re-applies when the window is resized,
    /// the resolution changes or the device rotates. On a normal PC screen it changes nothing.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private Rect _applied;
        private int _width;
        private int _height;

        private void OnEnable()
        {
            Apply();
        }

        private void Update()
        {
            Rect safe = Screen.safeArea;
            if (Screen.width != _width || Screen.height != _height || safe.x != _applied.x || safe.y != _applied.y || safe.width != _applied.width || safe.height != _applied.height)
            {
                Apply();
            }
        }

        private void Apply()
        {
            _width = Screen.width;
            _height = Screen.height;
            _applied = Screen.safeArea;
            if (_width <= 0 || _height <= 0)
            {
                return;
            }

            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(_applied.x / _width, _applied.y / _height);
            rect.anchorMax = new Vector2((_applied.x + _applied.width) / _width, (_applied.y + _applied.height) / _height);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}

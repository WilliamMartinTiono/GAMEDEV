using UnityEngine;
#if ENABLE_INPUT_SYSTEM && LEXORIA_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Lexoria.Managers
{
    /// <summary>
    /// Pointer (mouse or first touch) and pause-key state for gameplay code.
    /// Works with the Input System package or the legacy Input Manager,
    /// whichever the project has enabled.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InputManager : ManagerBase<InputManager>
    {
        /// <summary>When false all gameplay queries report no input (UI still works).</summary>
        public bool GameplayEnabled { get; set; } = true;

        public bool PointerDown => GameplayEnabled && ReadPointerDown();
        public bool PointerHeld => GameplayEnabled && ReadPointerHeld();
        public bool PointerUp => ReadPointerUp();
        public Vector2 PointerPosition => ReadPointerPosition();
        public bool PausePressed => ReadPausePressed();

#if ENABLE_INPUT_SYSTEM && LEXORIA_INPUT_SYSTEM
        private static bool ReadPointerDown()
        {
            Touchscreen touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
            {
                return true;
            }

            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
        }

        private static bool ReadPointerHeld()
        {
            Touchscreen touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.isPressed)
            {
                return true;
            }

            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.isPressed;
        }

        private static bool ReadPointerUp()
        {
            Touchscreen touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasReleasedThisFrame)
            {
                return true;
            }

            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasReleasedThisFrame;
        }

        private static Vector2 ReadPointerPosition()
        {
            Touchscreen touch = Touchscreen.current;
            if (touch != null && (touch.primaryTouch.press.isPressed || touch.primaryTouch.press.wasReleasedThisFrame))
            {
                return touch.primaryTouch.position.ReadValue();
            }

            Mouse mouse = Mouse.current;
            return mouse != null ? mouse.position.ReadValue() : Vector2.zero;
        }

        private static bool ReadPausePressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame);
        }
#else
        private static bool ReadPointerDown()
        {
            return Input.GetMouseButtonDown(0);
        }

        private static bool ReadPointerHeld()
        {
            return Input.GetMouseButton(0);
        }

        private static bool ReadPointerUp()
        {
            return Input.GetMouseButtonUp(0);
        }

        private static Vector2 ReadPointerPosition()
        {
            return Input.mousePosition;
        }

        private static bool ReadPausePressed()
        {
            return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
        }
#endif
    }
}

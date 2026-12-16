using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && LEXORIA_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Lexoria.Managers
{
    /// <summary>
    /// Pointer (mouse or first touch), typed letters and battle keys for
    /// gameplay code.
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

        /// <summary>Enter / numpad Enter: attack with the current word.</summary>
        public bool SubmitPressed => GameplayEnabled && ReadSubmitPressed();

        /// <summary>Backspace: take back the last letter.</summary>
        public bool BackspacePressed => GameplayEnabled && ReadBackspacePressed();

        /// <summary>Delete: clear the whole word.</summary>
        public bool ClearPressed => GameplayEnabled && ReadClearPressed();

        /// <summary>Adds the letters (a-z, lower case) pressed this frame to <paramref name="letters"/>.</summary>
        public void ReadTypedLetters(List<char> letters)
        {
            if (GameplayEnabled && letters != null)
            {
                CollectLetters(letters);
            }
        }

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
            // P is a letter, so only Escape pauses while words can be typed.
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
        }

        private static bool ReadSubmitPressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);
        }

        private static bool ReadBackspacePressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.backspaceKey.wasPressedThisFrame;
        }

        private static bool ReadClearPressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.deleteKey.wasPressedThisFrame;
        }

        private static void CollectLetters(List<char> letters)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.anyKey.wasPressedThisFrame)
            {
                return;
            }

            for (int i = 0; i < 26; i++)
            {
                if (keyboard[Key.A + i].wasPressedThisFrame)
                {
                    letters.Add((char)('a' + i));
                }
            }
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
            // P is a letter, so only Escape pauses while words can be typed.
            return Input.GetKeyDown(KeyCode.Escape);
        }

        private static bool ReadSubmitPressed()
        {
            return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        }

        private static bool ReadBackspacePressed()
        {
            return Input.GetKeyDown(KeyCode.Backspace);
        }

        private static bool ReadClearPressed()
        {
            return Input.GetKeyDown(KeyCode.Delete);
        }

        private static void CollectLetters(List<char> letters)
        {
            if (!Input.anyKeyDown)
            {
                return;
            }

            for (int i = 0; i < 26; i++)
            {
                if (Input.GetKeyDown(KeyCode.A + i))
                {
                    letters.Add((char)('a' + i));
                }
            }
        }
#endif
    }
}

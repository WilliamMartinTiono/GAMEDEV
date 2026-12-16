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

        /// <summary>Space: continue dialogue.</summary>
        public bool AdvancePressed => ReadAdvancePressed();

        /// <summary>Backspace: take back the last letter.</summary>
        public bool BackspacePressed => GameplayEnabled && ReadBackspacePressed();

        /// <summary>Delete: clear the whole word.</summary>
        public bool ClearPressed => GameplayEnabled && ReadClearPressed();

        // Typed characters, in order. Filled from text events, so fast typing
        // (several keys inside one frame) never loses a letter.
        private readonly List<char> _typedBuffer = new List<char>();

        /// <summary>
        /// Moves the letters (a-z, lower case) typed since the last call into
        /// <paramref name="letters"/>, in typing order.
        /// </summary>
        public void ReadTypedLetters(List<char> letters)
        {
            CollectLetters(_typedBuffer);
            if (GameplayEnabled && letters != null)
            {
                foreach (char c in _typedBuffer)
                {
                    char lower = char.ToLowerInvariant(c);
                    if (lower >= 'a' && lower <= 'z')
                    {
                        letters.Add(lower);
                    }
                }
            }

            _typedBuffer.Clear();
        }

        private void LateUpdate()
        {
            // Letters nobody read this frame (menus, busy board) are dropped, not saved for later.
            CollectLetters(_typedBuffer);
            _typedBuffer.Clear();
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

        private static bool ReadAdvancePressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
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

        private Keyboard _hookedKeyboard;

        private void CollectLetters(List<char> letters)
        {
            // Text events arrive straight into the buffer; just follow keyboard changes.
            Keyboard keyboard = Keyboard.current;
            if (keyboard == _hookedKeyboard)
            {
                return;
            }

            if (_hookedKeyboard != null)
            {
                _hookedKeyboard.onTextInput -= OnTextInput;
            }

            _hookedKeyboard = keyboard;
            if (_hookedKeyboard != null)
            {
                _hookedKeyboard.onTextInput += OnTextInput;
            }
        }

        private void OnTextInput(char character)
        {
            if (_typedBuffer.Count < 64)
            {
                _typedBuffer.Add(character);
            }
        }

        protected override void OnShutdown()
        {
            if (_hookedKeyboard != null)
            {
                _hookedKeyboard.onTextInput -= OnTextInput;
                _hookedKeyboard = null;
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

        private static bool ReadAdvancePressed()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }

        private static bool ReadBackspacePressed()
        {
            return Input.GetKeyDown(KeyCode.Backspace);
        }

        private static bool ReadClearPressed()
        {
            return Input.GetKeyDown(KeyCode.Delete);
        }

        private int _collectedFrame = -1;

        private void CollectLetters(List<char> letters)
        {
            // Input.inputString holds every character typed during this frame, in order.
            if (_collectedFrame == Time.frameCount)
            {
                return;
            }

            _collectedFrame = Time.frameCount;
            string typed = Input.inputString;
            if (!string.IsNullOrEmpty(typed))
            {
                letters.AddRange(typed);
            }
        }
#endif
    }
}

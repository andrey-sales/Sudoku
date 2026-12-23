using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Sudoku.Input
{
    public sealed class InputState
    {
        readonly HashSet<Keys> _queuedKeys = new HashSet<Keys>();
        readonly HashSet<Keys> _pressedThisFrame = new HashSet<Keys>();
        readonly Queue<Vector2> _queuedPresses = new Queue<Vector2>();

        KeyboardState _keyboard;
        bool _mouseWasDown;
        Vector2? _externalPointer;

        public bool UsesExternalPointer { get; set; }

        public Vector2 Pointer { get; private set; }

        public bool PointerPressed { get; private set; }

        public void QueueKeyPress(Keys key)
        {
            if (!_keyboard.IsKeyDown(key))
                _queuedKeys.Add(key);
        }

        public void QueuePointerPress(Vector2 screenPosition) => _queuedPresses.Enqueue(screenPosition);

        public void MovePointer(Vector2 screenPosition) => _externalPointer = screenPosition;

        public void Update(Func<Vector2, Vector2> toVirtual) =>
            Update(Keyboard.GetState(), Mouse.GetState(), toVirtual);

        public void Update(KeyboardState keyboard, MouseState mouse, Func<Vector2, Vector2> toVirtual)
        {
            KeyboardState previous = _keyboard;
            _keyboard = keyboard;

            _pressedThisFrame.Clear();
            foreach (Keys key in keyboard.GetPressedKeys())
                if (previous.IsKeyUp(key))
                    _pressedThisFrame.Add(key);
            _pressedThisFrame.UnionWith(_queuedKeys);
            _queuedKeys.Clear();

            bool mouseDown = mouse.LeftButton == ButtonState.Pressed;
            PointerPressed = !UsesExternalPointer && mouseDown && !_mouseWasDown;
            _mouseWasDown = mouseDown;

            if (!UsesExternalPointer)
                Pointer = toVirtual(new Vector2(mouse.X, mouse.Y));
            else if (_externalPointer.HasValue)
                Pointer = toVirtual(_externalPointer.Value);

            if (!PointerPressed && _queuedPresses.Count > 0)
            {
                PointerPressed = true;
                Pointer = toVirtual(_queuedPresses.Dequeue());
            }
        }

        public bool WasPressed(Keys key) => _pressedThisFrame.Contains(key);

        public bool WasAnyPressed(params Keys[] keys)
        {
            foreach (Keys key in keys)
                if (WasPressed(key))
                    return true;
            return false;
        }

        public int PressedDigit()
        {
            for (int digit = 1; digit <= 9; digit++)
                if (WasAnyPressed(Keys.D0 + digit, Keys.NumPad0 + digit))
                    return digit;
            return 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace CitadelRadialMenu.Input
{
    public static class KeyInjector
    {
        private sealed class KeyState
        {
            public int PressedTick = -1;
            public int ReleasedTick = -1;
            public float Remaining;
            public bool Down;
        }

        private static readonly FieldInfo ManagerField =
            typeof(TaleWorlds.InputSystem.Input).GetField("_inputManager", BindingFlags.NonPublic | BindingFlags.Static);

        private static readonly Dictionary<InputKey, KeyState> States = new Dictionary<InputKey, KeyState>();
        private static InjectingInputManager _wrapper;
        private static int _tick;
        private static bool _warned;

        public static int TickCount => _tick;

        public static bool IsInstalled => _wrapper != null && ManagerField?.GetValue(null) == _wrapper;

        public static IInputManager Real => _wrapper?.Inner ?? TaleWorlds.InputSystem.Input.InputManager;

        public static bool IsBusy
        {
            get
            {
                foreach (KeyState s in States.Values)
                    if (s.Down) return true;
                return false;
            }
        }

        public static void Tick(float dt)
        {
            EnsureInstalled();
            _tick++;
            foreach (KeyValuePair<InputKey, KeyState> pair in States)
            {
                KeyState s = pair.Value;
                if (!s.Down || s.PressedTick == _tick) continue;
                s.Remaining -= dt;
                if (s.Remaining > 0f) continue;
                s.Down = false;
                s.ReleasedTick = _tick;
            }
        }

        public static void Press(InputKey key, float holdSeconds)
        {
            if (key == InputKey.Invalid) return;
            EnsureInstalled();
            if (!States.TryGetValue(key, out KeyState s)) States[key] = s = new KeyState();
            s.PressedTick = _tick + 1;
            s.Remaining = Math.Max(0.001f, holdSeconds);
            s.Down = true;
        }

        public static void ReleaseAll()
        {
            foreach (KeyState s in States.Values)
            {
                if (!s.Down) continue;
                s.Down = false;
                s.ReleasedTick = _tick + 1;
            }
        }

        internal static bool InjectedPressed(InputKey key) =>
            States.TryGetValue(key, out KeyState s) && s.Down && s.PressedTick == _tick;

        internal static bool InjectedDown(InputKey key) =>
            States.TryGetValue(key, out KeyState s) && s.Down && _tick >= s.PressedTick;

        internal static bool InjectedReleased(InputKey key) =>
            States.TryGetValue(key, out KeyState s) && s.ReleasedTick == _tick;

        public static bool RealPressed(InputKey key) => Real?.IsKeyPressed(key) == true;

        public static bool RealDown(InputKey key) => Real?.IsKeyDown(key) == true;

        public static bool RealReleased(InputKey key) => Real?.IsKeyReleased(key) == true;

        private static void EnsureInstalled()
        {
            if (ManagerField == null)
            {
                if (!_warned)
                {
                    _warned = true;
                    Debug.Print("[CTLD_RadialMenu] Input manager field not found; key actions are disabled.");
                }
                return;
            }
            object current = ManagerField.GetValue(null);
            if (current == null || current == _wrapper) return;
            if (current is InjectingInputManager other)
            {
                _wrapper = other;
                return;
            }
            _wrapper = new InjectingInputManager((IInputManager)current);
            ManagerField.SetValue(null, _wrapper);
        }
    }
}

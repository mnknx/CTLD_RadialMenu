using System;
using System.Collections.Generic;
using System.Linq;
using CitadelRadialMenu.Config;
using TaleWorlds.InputSystem;

namespace CitadelRadialMenu.Input
{
    public static class KeyNames
    {
        private static readonly InputKey[] Modifiers =
            { InputKey.LeftControl, InputKey.RightControl, InputKey.LeftShift, InputKey.RightShift, InputKey.LeftAlt, InputKey.RightAlt };

        private static InputKey[] _capturable;

        public static IReadOnlyList<InputKey> Capturable
        {
            get
            {
                if (_capturable == null)
                    _capturable = Enum.GetValues(typeof(InputKey)).Cast<InputKey>()
                        .Where(k => k != InputKey.Invalid && !k.ToString().StartsWith("Controller", StringComparison.Ordinal))
                        .ToArray();
                return _capturable;
            }
        }

        public static bool IsModifier(InputKey key) => Array.IndexOf(Modifiers, key) >= 0;

        public static string Name(InputKey key)
        {
            switch (key)
            {
                case InputKey.Invalid: return "-";
                case InputKey.LeftControl: return "Ctrl";
                case InputKey.RightControl: return "RCtrl";
                case InputKey.LeftShift: return "Shift";
                case InputKey.RightShift: return "RShift";
                case InputKey.LeftAlt: return "Alt";
                case InputKey.RightAlt: return "AltGr";
                case InputKey.LeftMouseButton: return "LMB";
                case InputKey.RightMouseButton: return "RMB";
                case InputKey.MiddleMouseButton: return "MMB";
                case InputKey.X1MouseButton: return "Mouse4";
                case InputKey.X2MouseButton: return "Mouse5";
                case InputKey.MouseScrollUp: return "Wheel up";
                case InputKey.MouseScrollDown: return "Wheel down";
                case InputKey.BackSpace: return "Backspace";
                case InputKey.CapsLock: return "Caps Lock";
                case InputKey.Tilde: return "~";
                case InputKey.Minus: return "-";
                case InputKey.Equals: return "=";
                case InputKey.OpenBraces: return "[";
                case InputKey.CloseBraces: return "]";
                case InputKey.SemiColon: return ";";
                case InputKey.Apostrophe: return "'";
                case InputKey.BackSlash: return "\\";
                case InputKey.Comma: return ",";
                case InputKey.Period: return ".";
                case InputKey.Slash: return "/";
                case InputKey.PageUp: return "Page Up";
                case InputKey.PageDown: return "Page Down";
            }
            string s = key.ToString();
            if (s.Length == 2 && s[0] == 'D' && char.IsDigit(s[1])) return s.Substring(1);
            if (s.StartsWith("Numpad", StringComparison.Ordinal)) return "Num " + s.Substring(6);
            return s;
        }

        public static string Combo(KeyModifier modifier, InputKey key)
        {
            if (key == InputKey.Invalid) return "-";
            return modifier == KeyModifier.None ? Name(key) : modifier + "+" + Name(key);
        }

        public static string Chord(IEnumerable<InputKey> keys)
        {
            string s = string.Join(" + ", keys.Select(Name));
            return string.IsNullOrEmpty(s) ? "-" : s;
        }

        public static bool ModifierDown(KeyModifier modifier)
        {
            switch (modifier)
            {
                case KeyModifier.Ctrl: return KeyInjector.RealDown(InputKey.LeftControl) || KeyInjector.RealDown(InputKey.RightControl);
                case KeyModifier.Shift: return KeyInjector.RealDown(InputKey.LeftShift) || KeyInjector.RealDown(InputKey.RightShift);
                case KeyModifier.Alt: return KeyInjector.RealDown(InputKey.LeftAlt) || KeyInjector.RealDown(InputKey.RightAlt);
                default: return true;
            }
        }

        public static bool OtherModifierDown(KeyModifier wanted)
        {
            return (wanted != KeyModifier.Ctrl && ModifierDown(KeyModifier.Ctrl))
                   || (wanted != KeyModifier.Shift && ModifierDown(KeyModifier.Shift))
                   || (wanted != KeyModifier.Alt && ModifierDown(KeyModifier.Alt));
        }

        public static KeyModifier HeldModifier()
        {
            if (ModifierDown(KeyModifier.Ctrl)) return KeyModifier.Ctrl;
            if (ModifierDown(KeyModifier.Shift)) return KeyModifier.Shift;
            if (ModifierDown(KeyModifier.Alt)) return KeyModifier.Alt;
            return KeyModifier.None;
        }

        public static bool ComboPressed(KeyModifier modifier, InputKey key)
        {
            if (key == InputKey.Invalid || !KeyInjector.RealPressed(key)) return false;
            return ModifierDown(modifier) && !OtherModifierDown(modifier);
        }

        public static InputKey FirstPressed(bool allowModifiers, bool allowLeftMouse)
        {
            foreach (InputKey k in Capturable)
            {
                if (!allowModifiers && IsModifier(k)) continue;
                if (!allowLeftMouse && k == InputKey.LeftMouseButton) continue;
                if (KeyInjector.RealPressed(k)) return k;
            }
            return InputKey.Invalid;
        }

        public static List<InputKey> HeldModifiers()
        {
            var list = new List<InputKey>();
            if (ModifierDown(KeyModifier.Ctrl)) list.Add(InputKey.LeftControl);
            if (ModifierDown(KeyModifier.Shift)) list.Add(InputKey.LeftShift);
            if (ModifierDown(KeyModifier.Alt)) list.Add(InputKey.LeftAlt);
            return list;
        }
    }
}

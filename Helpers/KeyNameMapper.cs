using System;
using System.Collections.Generic;

namespace AmazePTT.Helpers
{
    public static class KeyNameMapper
    {
        private static readonly Dictionary<int, string> KnownKeys = new()
        {
            { 0x01, "Left Mouse Button" },
            { 0x02, "Right Mouse Button" },
            { 0x04, "Middle Mouse Button" },
            { 0x05, "Mouse Button 4 (X1)" },
            { 0x06, "Mouse Button 5 (X2)" },
            { 0x08, "Backspace" },
            { 0x09, "Tab" },
            { 0x0D, "Enter" },
            { 0x10, "Shift" },
            { 0x11, "Control" },
            { 0x12, "Alt" },
            { 0x13, "Pause" },
            { 0x14, "Caps Lock" },
            { 0x1B, "Escape" },
            { 0x20, "Space" },
            { 0x21, "Page Up" },
            { 0x22, "Page Down" },
            { 0x23, "End" },
            { 0x24, "Home" },
            { 0x25, "Left Arrow" },
            { 0x26, "Up Arrow" },
            { 0x27, "Right Arrow" },
            { 0x28, "Down Arrow" },
            { 0x2C, "Print Screen" },
            { 0x2D, "Insert" },
            { 0x2E, "Delete" },
            { 0x5B, "Left Windows" },
            { 0x5C, "Right Windows" },
            { 0x60, "Numpad 0" },
            { 0x61, "Numpad 1" },
            { 0x62, "Numpad 2" },
            { 0x63, "Numpad 3" },
            { 0x64, "Numpad 4" },
            { 0x65, "Numpad 5" },
            { 0x66, "Numpad 6" },
            { 0x67, "Numpad 7" },
            { 0x68, "Numpad 8" },
            { 0x69, "Numpad 9" },
            { 0x6A, "Numpad *" },
            { 0x6B, "Numpad +" },
            { 0x6D, "Numpad -" },
            { 0x6E, "Numpad ." },
            { 0x6F, "Numpad /" },
            { 0x70, "F1" },
            { 0x71, "F2" },
            { 0x72, "F3" },
            { 0x73, "F4" },
            { 0x74, "F5" },
            { 0x75, "F6" },
            { 0x76, "F7" },
            { 0x77, "F8" },
            { 0x78, "F9" },
            { 0x79, "F10" },
            { 0x7A, "F11" },
            { 0x7B, "F12" },
            { 0x90, "Num Lock" },
            { 0x91, "Scroll Lock" },
            { 0xA0, "Left Shift" },
            { 0xA1, "Right Shift" },
            { 0xA2, "Left Control" },
            { 0xA3, "Right Control" },
            { 0xA4, "Left Alt" },
            { 0xA5, "Right Alt" },
            { 0xBA, "; (Semicolon)" },
            { 0xBB, "= (Equals)" },
            { 0xBC, ", (Comma)" },
            { 0xBD, "- (Minus)" },
            { 0xBE, ". (Period)" },
            { 0xBF, "/ (Slash)" },
            { 0xC0, "` (Grave Accent / Tilde)" },
            { 0xDB, "[ (Left Bracket)" },
            { 0xDC, "\\ (Backslash)" },
            { 0xDD, "] (Right Bracket)" },
            { 0xDE, "' (Single Quote)" }
        };

        public static string GetKeyName(int vkCode)
        {
            if (KnownKeys.TryGetValue(vkCode, out var name))
            {
                return name;
            }

            // Letters A-Z (0x41 to 0x5A)
            if (vkCode >= 0x41 && vkCode <= 0x5A)
            {
                return ((char)vkCode).ToString();
            }

            // Digits 0-9 (0x30 to 0x39)
            if (vkCode >= 0x30 && vkCode <= 0x39)
            {
                return ((char)vkCode).ToString();
            }

            return $"Key 0x{vkCode:X2}";
        }
    }
}

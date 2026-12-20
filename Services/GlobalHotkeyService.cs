using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace AmazePTT.Services
{
    public class GlobalHotkeyService : IGlobalHotkeyService
    {
        public event Action<int>? KeyCaptured;
        public event Action? PttPressed;
        event Action? IGlobalHotkeyService.PttReleased { add => PttReleased += value; remove => PttReleased -= value; }
        public event Action? PttReleased;

        private readonly HashSet<int> _targetKeyCodes = new() { 0x20 };
        private readonly HashSet<int> _pressedPttKeys = new();

        public int TargetKeyCode
        {
            get => _targetKeyCodes.FirstOrDefault();
            set
            {
                _targetKeyCodes.Clear();
                _targetKeyCodes.Add(value);
            }
        }

        public void SetTargetKeyCodes(IEnumerable<int> keyCodes)
        {
            _targetKeyCodes.Clear();
            foreach (var k in keyCodes)
            {
                _targetKeyCodes.Add(k);
            }

            // Clean up pressed keys that are no longer targets
            bool wasActive = _pressedPttKeys.Count > 0;
            _pressedPttKeys.RemoveWhere(k => !_targetKeyCodes.Contains(k));
            if (wasActive && _pressedPttKeys.Count == 0)
            {
                _dispatcher.BeginInvoke(() => PttReleased?.Invoke());
            }
        }

        public bool IsCapturingKey { get; private set; }

        private IntPtr _keyboardHookId = IntPtr.Zero;
        private IntPtr _mouseHookId = IntPtr.Zero;
        private LowLevelProc? _keyboardProc;
        private LowLevelProc? _mouseProc;
        private readonly Dispatcher _dispatcher;

        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;

        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;

        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MBUTTONUP = 0x0208;
        private const int WM_XBUTTONDOWN = 0x020B;
        private const int WM_XBUTTONUP = 0x020C;

        private delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);

        public GlobalHotkeyService()
        {
            _dispatcher = Dispatcher.CurrentDispatcher;
        }

        public void StartHook()
        {
            if (_keyboardHookId != IntPtr.Zero) return;

            _keyboardProc = KeyboardHookCallback;
            _mouseProc = MouseHookCallback;

            IntPtr moduleHandle = GetModuleHandle(null);

            _keyboardHookId = SetWindowsHookEx(WH_KEYBOARD_LL, _keyboardProc, moduleHandle, 0);
            if (_keyboardHookId == IntPtr.Zero)
            {
                int error = Marshal.GetLastWin32Error();
                System.Diagnostics.Debug.WriteLine($"Failed to set keyboard hook. Error code: {error}");
            }

            _mouseHookId = SetWindowsHookEx(WH_MOUSE_LL, _mouseProc, moduleHandle, 0);
            if (_mouseHookId == IntPtr.Zero)
            {
                int error = Marshal.GetLastWin32Error();
                System.Diagnostics.Debug.WriteLine($"Failed to set mouse hook. Error code: {error}");
            }
        }

        public void StopHook()
        {
            if (_keyboardHookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_keyboardHookId);
                _keyboardHookId = IntPtr.Zero;
            }

            if (_mouseHookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_mouseHookId);
                _mouseHookId = IntPtr.Zero;
            }
        }

        public void StartCaptureKey()
        {
            IsCapturingKey = true;
        }

        public void StopCaptureKey()
        {
            IsCapturingKey = false;
        }

        private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                int vkCode = Marshal.ReadInt32(lParam);

                if (IsCapturingKey)
                {
                    if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN)
                    {
                        IsCapturingKey = false;
                        _dispatcher.BeginInvoke(() => KeyCaptured?.Invoke(vkCode));
                        return (IntPtr)1; // Consume key during capture
                    }
                }
                else
                {
                    if (_targetKeyCodes.Contains(vkCode))
                    {
                        if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN)
                        {
                            if (_pressedPttKeys.Add(vkCode) && _pressedPttKeys.Count == 1)
                            {
                                _dispatcher.BeginInvoke(() => PttPressed?.Invoke());
                            }
                        }
                        else if (msg == WM_KEYUP || msg == WM_SYSKEYUP)
                        {
                            if (_pressedPttKeys.Remove(vkCode) && _pressedPttKeys.Count == 0)
                            {
                                _dispatcher.BeginInvoke(() => PttReleased?.Invoke());
                            }
                        }
                    }
                }
            }

            return CallNextHookEx(_keyboardHookId, nCode, wParam, lParam);
        }

        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                int vkCode = 0;

                if (msg == WM_MBUTTONDOWN || msg == WM_MBUTTONUP)
                {
                    vkCode = 0x04; // Middle mouse
                }
                else if (msg == WM_XBUTTONDOWN || msg == WM_XBUTTONUP)
                {
                    MSLLHOOKSTRUCT mouseStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                    int xButton = (mouseStruct.mouseData >> 16) & 0xFFFF;
                    vkCode = (xButton == 1) ? 0x05 : 0x06; // Mouse4 (X1) or Mouse5 (X2)
                }

                if (vkCode != 0)
                {
                    bool isDown = (msg == WM_MBUTTONDOWN || msg == WM_XBUTTONDOWN);

                    if (IsCapturingKey)
                    {
                        if (isDown)
                        {
                            IsCapturingKey = false;
                            _dispatcher.BeginInvoke(() => KeyCaptured?.Invoke(vkCode));
                            return (IntPtr)1;
                        }
                    }
                    else if (_targetKeyCodes.Contains(vkCode))
                    {
                        if (isDown)
                        {
                            if (_pressedPttKeys.Add(vkCode) && _pressedPttKeys.Count == 1)
                            {
                                _dispatcher.BeginInvoke(() => PttPressed?.Invoke());
                            }
                        }
                        else
                        {
                            if (_pressedPttKeys.Remove(vkCode) && _pressedPttKeys.Count == 0)
                            {
                                _dispatcher.BeginInvoke(() => PttReleased?.Invoke());
                            }
                        }
                    }
                }
            }

            return CallNextHookEx(_mouseHookId, nCode, wParam, lParam);
        }

        public void Dispose()
        {
            StopHook();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public int mouseData;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string? lpModuleName);
    }
}

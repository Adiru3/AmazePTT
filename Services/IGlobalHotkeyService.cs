using System;
using System.Collections.Generic;

namespace AmazePTT.Services
{
    public interface IGlobalHotkeyService : IDisposable
    {
        event Action<int>? KeyCaptured;
        event Action? PttPressed;
        event Action? PttReleased;

        int TargetKeyCode { get; set; }
        void SetTargetKeyCodes(IEnumerable<int> keyCodes);
        bool IsCapturingKey { get; }
        void StartCaptureKey();
        void StopCaptureKey();
        void StartHook();
        void StopHook();
    }
}

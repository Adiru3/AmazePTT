using System;
using System.Collections.Generic;

namespace AmazePTT.Models
{
    public class AppSettings
    {
        public string SelectedDeviceId { get; set; } = string.Empty;
        public int PttKeyCode { get; set; } = 0x20; // Legacy default: Space key
        public List<int> PttKeyCodes { get; set; } = new List<int> { 0x20 }; // Multi-key PTT list
        public float MicrophoneVolume { get; set; } = 1.0f; // 0.0 - 1.0
        public float VolumeBoostDb { get; set; } = 0.0f; // 0 - 20 dB
        public bool AutoStartWithWindows { get; set; } = false;
        public bool StartMinimized { get; set; } = false;
        public bool MuteWhenKeyReleased { get; set; } = true; // Push-to-talk mode
        public string Theme { get; set; } = "Dark"; // "Dark" or "Light"
    }
}

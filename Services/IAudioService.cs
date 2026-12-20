using System;
using System.Collections.Generic;
using AmazePTT.Models;

namespace AmazePTT.Services
{
    public interface IAudioService : IDisposable
    {
        event Action<float>? PeakMeterUpdated;
        event Action<bool>? MuteStateChanged;

        List<AudioDeviceItem> GetCaptureDevices();
        void SelectDevice(string deviceId);
        void SetMute(bool isMuted);
        bool IsMuted { get; }
        void SetVolume(float volumeScalar); // 0.0 to 1.0
        float GetVolume();
        void SetBoostDb(float boostDb); // 0.0 to 20.0 dB
        float GetBoostDb();
    }
}

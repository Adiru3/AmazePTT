using System;
using System.Collections.Generic;
using System.Windows.Threading;
using AmazePTT.Models;
using NAudio.CoreAudioApi;

namespace AmazePTT.Services
{
    public class AudioService : IAudioService
    {
        private MMDeviceEnumerator? _deviceEnumerator;
        private MMDevice? _selectedDevice;
        private readonly DispatcherTimer _meterTimer;
        private float _boostDb = 0.0f;
        private float _targetVolumeScalar = 1.0f;
        private bool _isMuted = true;
        private bool _isDisposed = false;

        public event Action<float>? PeakMeterUpdated;
        public event Action<bool>? MuteStateChanged;

        public AudioService()
        {
            _deviceEnumerator = new MMDeviceEnumerator();
            _meterTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(30)
            };
            _meterTimer.Tick += OnMeterTimerTick;
            _meterTimer.Start();

            // Safety fail-safe: Ensure mic is unmuted and volume restored if process exits or crashes
            AppDomain.CurrentDomain.ProcessExit += (s, e) => RestoreDefaultAudioState();
            AppDomain.CurrentDomain.UnhandledException += (s, e) => RestoreDefaultAudioState();
        }

        public List<AudioDeviceItem> GetCaptureDevices()
        {
            var list = new List<AudioDeviceItem>();
            if (_deviceEnumerator == null) return list;

            try
            {
                var devices = _deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);
                MMDevice? defaultDevice = null;
                try
                {
                    defaultDevice = _deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);
                }
                catch { }

                foreach (var device in devices)
                {
                    bool isDefault = defaultDevice != null && device.ID == defaultDevice.ID;
                    list.Add(new AudioDeviceItem
                    {
                        Id = device.ID,
                        Name = device.FriendlyName,
                        IsDefault = isDefault
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error enumerating capture devices: {ex.Message}");
            }

            return list;
        }

        public void SelectDevice(string deviceId)
        {
            if (_deviceEnumerator == null) return;

            try
            {
                MMDevice? newDevice = null;
                if (!string.IsNullOrEmpty(deviceId))
                {
                    try
                    {
                        newDevice = _deviceEnumerator.GetDevice(deviceId);
                    }
                    catch
                    {
                        // Device fallback
                    }
                }

                if (newDevice == null)
                {
                    try
                    {
                        newDevice = _deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);
                    }
                    catch { }
                }

                // If switching devices, restore the old device first
                if (_selectedDevice != null && _selectedDevice.ID != newDevice?.ID)
                {
                    RestoreDefaultAudioState();
                }

                _selectedDevice = newDevice;

                // Enforce initial mute and volume state on new device
                ApplyAudioState();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error selecting device: {ex.Message}");
            }
        }

        public void SetMute(bool isMuted)
        {
            _isMuted = isMuted;
            ApplyAudioState();
            MuteStateChanged?.Invoke(isMuted);
        }

        public bool IsMuted => _isMuted;

        public void SetVolume(float volumeScalar)
        {
            _targetVolumeScalar = Math.Clamp(volumeScalar, 0.0f, 1.0f);
            ApplyAudioState();
        }

        public float GetVolume() => _targetVolumeScalar;

        public void SetBoostDb(float boostDb)
        {
            _boostDb = Math.Clamp(boostDb, 0.0f, 20.0f);
        }

        public float GetBoostDb() => _boostDb;

        private void ApplyAudioState()
        {
            if (_selectedDevice == null || _isDisposed) return;

            try
            {
                if (_isMuted)
                {
                    // Dual Mute Protection: Set Windows Endpoint Mute = true AND set Volume Scalar = 0%
                    _selectedDevice.AudioEndpointVolume.Mute = true;
                    _selectedDevice.AudioEndpointVolume.MasterVolumeLevelScalar = 0.0f;
                }
                else
                {
                    // Unmuted for Transmission: Set Mute = false AND restore target volume scalar
                    _selectedDevice.AudioEndpointVolume.Mute = false;
                    _selectedDevice.AudioEndpointVolume.MasterVolumeLevelScalar = _targetVolumeScalar;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying audio state: {ex.Message}");
            }
        }

        public void RestoreDefaultAudioState()
        {
            if (_selectedDevice == null) return;

            try
            {
                // Unmute mic and restore volume level so mic works normally when app is closed/not running
                _selectedDevice.AudioEndpointVolume.Mute = false;
                float restoreVol = (_targetVolumeScalar > 0.05f) ? _targetVolumeScalar : 1.0f;
                _selectedDevice.AudioEndpointVolume.MasterVolumeLevelScalar = restoreVol;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to restore audio state on exit: {ex.Message}");
            }
        }

        private void OnMeterTimerTick(object? sender, EventArgs e)
        {
            if (_selectedDevice == null || _isMuted || _isDisposed)
            {
                PeakMeterUpdated?.Invoke(0.0f);
                return;
            }

            try
            {
                float rawPeak = _selectedDevice.AudioMeterInformation.MasterPeakValue; // 0.0 to 1.0
                
                // Calculate boost multiplier based on dB: multiplier = 10^(dB/20)
                float boostFactor = (float)Math.Pow(10, _boostDb / 20.0);
                float boostedPeak = Math.Clamp(rawPeak * boostFactor, 0.0f, 1.0f);

                PeakMeterUpdated?.Invoke(boostedPeak);
            }
            catch
            {
                PeakMeterUpdated?.Invoke(0.0f);
            }
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            _meterTimer.Stop();
            RestoreDefaultAudioState();

            _selectedDevice?.Dispose();
            _deviceEnumerator?.Dispose();
            _deviceEnumerator = null;
        }
    }
}

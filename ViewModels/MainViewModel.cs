using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AmazePTT.Helpers;
using AmazePTT.Models;
using AmazePTT.Services;

namespace AmazePTT.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IConfigService _configService;
        private readonly IAudioService _audioService;
        private readonly IGlobalHotkeyService _hotkeyService;
        private readonly IAutostartService _autostartService;

        public ObservableCollection<AudioDeviceItem> Devices { get; } = new();
        public ObservableCollection<PttKeyItem> PttKeyItems { get; } = new();

        private AudioDeviceItem? _selectedDevice;
        public AudioDeviceItem? SelectedDevice
        {
            get => _selectedDevice;
            set
            {
                if (_selectedDevice != value)
                {
                    _selectedDevice = value;
                    OnPropertyChanged();

                    if (value != null)
                    {
                        _audioService.SelectDevice(value.Id);
                        _configService.Settings.SelectedDeviceId = value.Id;
                        _configService.SaveConfig();

                        _audioService.SetVolume(_configService.Settings.MicrophoneVolume);
                        _audioService.SetBoostDb(_configService.Settings.VolumeBoostDb);
                        
                        if (_configService.Settings.MuteWhenKeyReleased)
                        {
                            _audioService.SetMute(true);
                        }
                    }
                }
            }
        }

        private bool _isRecordingKey;
        public bool IsRecordingKey
        {
            get => _isRecordingKey;
            set
            {
                if (_isRecordingKey != value)
                {
                    _isRecordingKey = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RecordKeyButtonText));
                    OnPropertyChanged(nameof(AddKeyButtonText));
                }
            }
        }

        private bool _isExtraKeysExpanded;
        public bool IsExtraKeysExpanded
        {
            get => _isExtraKeysExpanded;
            set
            {
                if (_isExtraKeysExpanded != value)
                {
                    _isExtraKeysExpanded = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ToggleMenuArrow));
                }
            }
        }

        public string ToggleMenuArrow => IsExtraKeysExpanded ? "Hide Hotkey List" : "Manage / Add More Keys";

        public string RecordKeyButtonText
        {
            get
            {
                if (IsRecordingKey) return "Press any key...";
                if (PttKeyItems.Count == 0) return "No Key Assigned";
                if (PttKeyItems.Count == 1) return PttKeyItems[0].Name;
                return $"{PttKeyItems[0].Name} (+{PttKeyItems.Count - 1} extra)";
            }
        }

        public string AddKeyButtonText => IsRecordingKey ? "Press key now..." : "Add New Hotkey";

        private float _volumePercentage;
        public float VolumePercentage
        {
            get => _volumePercentage;
            set
            {
                float clamped = Math.Clamp(value, 0f, 100f);
                if (Math.Abs(_volumePercentage - clamped) > 0.01f)
                {
                    _volumePercentage = clamped;
                    OnPropertyChanged();

                    float scalar = clamped / 100.0f;
                    _audioService.SetVolume(scalar);
                    _configService.Settings.MicrophoneVolume = scalar;
                    _configService.SaveConfig();
                }
            }
        }

        private float _boostDb;
        public float BoostDb
        {
            get => _boostDb;
            set
            {
                float clamped = Math.Clamp(value, 0f, 20f);
                if (Math.Abs(_boostDb - clamped) > 0.01f)
                {
                    _boostDb = clamped;
                    OnPropertyChanged();

                    _audioService.SetBoostDb(clamped);
                    _configService.Settings.VolumeBoostDb = clamped;
                    _configService.SaveConfig();
                }
            }
        }

        private float _audioLevel;
        public float AudioLevel
        {
            get => _audioLevel;
            private set
            {
                if (Math.Abs(_audioLevel - value) > 0.001f)
                {
                    _audioLevel = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isMuted = true;
        public bool IsMuted
        {
            get => _isMuted;
            private set
            {
                if (_isMuted != value)
                {
                    _isMuted = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PttStatusText));
                    OnPropertyChanged(nameof(PttStatusColor));
                }
            }
        }

        public string PttStatusText => IsMuted ? "MUTED (Standby)" : "TRANSMITTING (Live)";
        public string PttStatusColor => IsMuted ? "#FF4A4A" : "#00FF66";

        public bool AutoStartWithWindows
        {
            get => _configService.Settings.AutoStartWithWindows;
            set
            {
                if (_configService.Settings.AutoStartWithWindows != value)
                {
                    _configService.Settings.AutoStartWithWindows = value;
                    _configService.SaveConfig();
                    _autostartService.SetAutostart(value);
                    OnPropertyChanged();
                }
            }
        }

        public bool StartMinimized
        {
            get => _configService.Settings.StartMinimized;
            set
            {
                if (_configService.Settings.StartMinimized != value)
                {
                    _configService.Settings.StartMinimized = value;
                    _configService.SaveConfig();
                    OnPropertyChanged();
                }
            }
        }

        public event Action<string>? ThemeChanged;

        public string Theme
        {
            get => ThemeManager.NormalizeTheme(_configService.Settings.Theme);
            set
            {
                string normalized = ThemeManager.NormalizeTheme(value);
                if (!string.Equals(_configService.Settings.Theme, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    _configService.Settings.Theme = normalized;
                    _configService.SaveConfig();
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsDarkTheme));
                    OnPropertyChanged(nameof(IsLightTheme));
                    ThemeChanged?.Invoke(normalized);
                }
            }
        }

        public bool IsDarkTheme
        {
            get => Theme == ThemeManager.DarkTheme;
            set
            {
                if (value)
                {
                    Theme = ThemeManager.DarkTheme;
                }
            }
        }

        public bool IsLightTheme
        {
            get => Theme == ThemeManager.LightTheme;
            set
            {
                if (value)
                {
                    Theme = ThemeManager.LightTheme;
                }
            }
        }

        public ICommand RecordKeyCommand { get; }
        public ICommand AddKeyCommand { get; }
        public ICommand RemoveKeyCommand { get; }
        public ICommand ToggleExtraKeysMenuCommand { get; }
        public ICommand RefreshDevicesCommand { get; }
        public ICommand SetThemeCommand { get; }
        public ICommand ToggleThemeCommand { get; }

        public MainViewModel(
            IConfigService configService,
            IAudioService audioService,
            IGlobalHotkeyService hotkeyService,
            IAutostartService autostartService)
        {
            _configService = configService;
            _audioService = audioService;
            _hotkeyService = hotkeyService;
            _autostartService = autostartService;

            RecordKeyCommand = new RelayCommand(OnRecordMainKey);
            AddKeyCommand = new RelayCommand(OnStartAddKey);
            RemoveKeyCommand = new RelayCommand(OnRemoveKey);
            ToggleExtraKeysMenuCommand = new RelayCommand(() => IsExtraKeysExpanded = !IsExtraKeysExpanded);
            RefreshDevicesCommand = new RelayCommand(LoadAudioDevices);
            SetThemeCommand = new RelayCommand(param =>
            {
                if (param is string themeName)
                {
                    Theme = themeName;
                }
            });
            ToggleThemeCommand = new RelayCommand(() =>
            {
                Theme = IsDarkTheme ? ThemeManager.LightTheme : ThemeManager.DarkTheme;
            });

            // Subscriptions
            _audioService.PeakMeterUpdated += OnPeakMeterUpdated;
            _audioService.MuteStateChanged += OnMuteStateChanged;

            _hotkeyService.KeyCaptured += OnKeyCaptured;
            _hotkeyService.PttPressed += OnPttPressed;
            _hotkeyService.PttReleased += OnPttReleased;
            _hotkeyService.StartHook();

            // Load saved hotkeys
            SyncPttKeyItemsFromSettings();

            // Load initial settings
            VolumePercentage = _configService.Settings.MicrophoneVolume * 100.0f;
            BoostDb = _configService.Settings.VolumeBoostDb;

            // Load devices
            LoadAudioDevices();
        }

        private void SyncPttKeyItemsFromSettings()
        {
            PttKeyItems.Clear();
            var keyCodes = _configService.Settings.PttKeyCodes ?? new List<int> { _configService.Settings.PttKeyCode };
            foreach (var code in keyCodes)
            {
                PttKeyItems.Add(new PttKeyItem
                {
                    VkCode = code,
                    Name = KeyNameMapper.GetKeyName(code)
                });
            }

            _hotkeyService.SetTargetKeyCodes(PttKeyItems.Select(k => k.VkCode));
            OnPropertyChanged(nameof(RecordKeyButtonText));
        }

        private void SavePttKeyItemsToSettings()
        {
            var list = PttKeyItems.Select(k => k.VkCode).ToList();
            _configService.Settings.PttKeyCodes = list;
            if (list.Count > 0)
            {
                _configService.Settings.PttKeyCode = list[0];
            }
            _configService.SaveConfig();
            _hotkeyService.SetTargetKeyCodes(list);
            OnPropertyChanged(nameof(RecordKeyButtonText));
        }

        private bool _isReplacingPrimary;

        private void OnRecordMainKey()
        {
            if (IsRecordingKey)
            {
                _hotkeyService.StopCaptureKey();
                IsRecordingKey = false;
            }
            else
            {
                _isReplacingPrimary = true;
                IsRecordingKey = true;
                _hotkeyService.StartCaptureKey();
            }
        }

        private void OnStartAddKey()
        {
            if (IsRecordingKey)
            {
                _hotkeyService.StopCaptureKey();
                IsRecordingKey = false;
            }
            else
            {
                _isReplacingPrimary = false;
                IsRecordingKey = true;
                _hotkeyService.StartCaptureKey();
            }
        }

        private void OnKeyCaptured(int vkCode)
        {
            IsRecordingKey = false;

            if (_isReplacingPrimary)
            {
                // Replace or set primary key
                if (PttKeyItems.Count > 0)
                {
                    PttKeyItems[0] = new PttKeyItem { VkCode = vkCode, Name = KeyNameMapper.GetKeyName(vkCode) };
                }
                else
                {
                    PttKeyItems.Add(new PttKeyItem { VkCode = vkCode, Name = KeyNameMapper.GetKeyName(vkCode) });
                }
            }
            else
            {
                // Add new key to list if not already present
                if (!PttKeyItems.Any(k => k.VkCode == vkCode))
                {
                    PttKeyItems.Add(new PttKeyItem { VkCode = vkCode, Name = KeyNameMapper.GetKeyName(vkCode) });
                }
            }

            SavePttKeyItemsToSettings();
        }

        private void OnRemoveKey(object? parameter)
        {
            if (parameter is PttKeyItem item)
            {
                PttKeyItems.Remove(item);
                SavePttKeyItemsToSettings();
            }
            else if (parameter is int vkCode)
            {
                var target = PttKeyItems.FirstOrDefault(k => k.VkCode == vkCode);
                if (target != null)
                {
                    PttKeyItems.Remove(target);
                    SavePttKeyItemsToSettings();
                }
            }
        }

        private void LoadAudioDevices()
        {
            Devices.Clear();
            var devicesList = _audioService.GetCaptureDevices();
            foreach (var d in devicesList)
            {
                Devices.Add(d);
            }

            var savedId = _configService.Settings.SelectedDeviceId;
            var targetDevice = Devices.FirstOrDefault(d => d.Id == savedId) ?? Devices.FirstOrDefault(d => d.IsDefault) ?? Devices.FirstOrDefault();
            
            if (targetDevice != null)
            {
                SelectedDevice = targetDevice;
            }
        }

        private void OnPttPressed()
        {
            _audioService.SetMute(false);
            IsMuted = false;
        }

        private void OnPttReleased()
        {
            if (_configService.Settings.MuteWhenKeyReleased)
            {
                _audioService.SetMute(true);
                IsMuted = true;
            }
        }

        private void OnPeakMeterUpdated(float peakValue)
        {
            AudioLevel = peakValue;
        }

        private void OnMuteStateChanged(bool isMuted)
        {
            IsMuted = isMuted;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

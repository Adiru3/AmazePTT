using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AmazePTT.Helpers;
using AmazePTT.Models;

namespace AmazePTT.Services
{
    public class ConfigService : IConfigService
    {
        private readonly string _configDirectory;
        private readonly string _configFilePath;

        public AppSettings Settings { get; private set; } = new AppSettings();

        public ConfigService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _configDirectory = Path.Combine(appDataPath, "AmazePTT");
            _configFilePath = Path.Combine(_configDirectory, "config.json");
            LoadConfig();
        }

        public void LoadConfig()
        {
            try
            {
                if (!Directory.Exists(_configDirectory))
                {
                    Directory.CreateDirectory(_configDirectory);
                }

                if (File.Exists(_configFilePath))
                {
                    string json = File.ReadAllText(_configFilePath);
                    var deserialized = JsonSerializer.Deserialize<AppSettings>(json);
                    if (deserialized != null)
                    {
                        Settings = deserialized;
                        if (Settings.PttKeyCodes == null || Settings.PttKeyCodes.Count == 0)
                        {
                            Settings.PttKeyCodes = new List<int> { Settings.PttKeyCode != 0 ? Settings.PttKeyCode : 0x20 };
                        }
                        Settings.Theme = ThemeManager.NormalizeTheme(Settings.Theme);
                        return;
                    }
                }

                // If file doesn't exist or deserialization failed, create defaults and save
                Settings = new AppSettings();
                SaveConfig();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load config: {ex.Message}");
                Settings = new AppSettings();
            }
        }

        public void SaveConfig()
        {
            try
            {
                if (!Directory.Exists(_configDirectory))
                {
                    Directory.CreateDirectory(_configDirectory);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Settings, options);
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save config: {ex.Message}");
            }
        }
    }
}

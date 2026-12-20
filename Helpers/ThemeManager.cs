using System;
using System.Windows;

namespace AmazePTT.Helpers
{
    public static class ThemeManager
    {
        public const string DarkTheme = "Dark";
        public const string LightTheme = "Light";

        private const string DarkThemeUri = "Themes/DarkTheme.xaml";
        private const string LightThemeUri = "Themes/LightTheme.xaml";

        private static ResourceDictionary? _currentThemeDictionary;

        public static string NormalizeTheme(string? theme)
        {
            return string.Equals(theme, LightTheme, StringComparison.OrdinalIgnoreCase)
                ? LightTheme
                : DarkTheme;
        }

        public static void ApplyTheme(string? theme)
        {
            var app = System.Windows.Application.Current;
            if (app == null) return;

            string normalized = NormalizeTheme(theme);
            string uriPath = normalized == LightTheme ? LightThemeUri : DarkThemeUri;

            var newDictionary = new ResourceDictionary
            {
                Source = new Uri(uriPath, UriKind.Relative)
            };

            var merged = app.Resources.MergedDictionaries;

            if (_currentThemeDictionary != null)
            {
                merged.Remove(_currentThemeDictionary);
            }
            else
            {
                for (int i = merged.Count - 1; i >= 0; i--)
                {
                    var src = merged[i].Source?.OriginalString;
                    if (src != null && (src.Contains("DarkTheme.xaml", StringComparison.OrdinalIgnoreCase) ||
                                        src.Contains("LightTheme.xaml", StringComparison.OrdinalIgnoreCase)))
                    {
                        merged.RemoveAt(i);
                    }
                }
            }

            merged.Insert(0, newDictionary);
            _currentThemeDictionary = newDictionary;
        }
    }
}

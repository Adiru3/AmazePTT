using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using AmazePTT.Helpers;
using AmazePTT.Services;
using AmazePTT.ViewModels;

namespace AmazePTT
{
    public partial class MainWindow : Window
    {
        private const string GitHubUrl = "https://github.com/Adiru3";
        private const string DonateUrl = "https://adiru3.github.io/Donate/";

        private readonly ConfigService _configService;
        private readonly AudioService _audioService;
        private readonly GlobalHotkeyService _hotkeyService;
        private readonly AutostartService _autostartService;
        private readonly MainViewModel _viewModel;

        private NotifyIcon? _notifyIcon;
        private bool _isExplicitExit = false;

        public MainWindow()
        {
            InitializeComponent();

            _configService = new ConfigService();
            _audioService = new AudioService();
            _hotkeyService = new GlobalHotkeyService();
            _autostartService = new AutostartService();

            _viewModel = new MainViewModel(_configService, _audioService, _hotkeyService, _autostartService);
            _viewModel.ThemeChanged += ApplyWindowTheme;
            DataContext = _viewModel;

            ApplyWindowTheme(_viewModel.Theme);
            InitializeTrayIcon();

            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (_viewModel.StartMinimized)
            {
                HideToTray();
            }
        }

        private void InitializeTrayIcon()
        {
            _notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "AmazePTT - Push-to-Talk",
                Visible = true
            };

            _notifyIcon.DoubleClick += (s, e) => RestoreFromTray();

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Open AmazePTT", null, (s, e) => RestoreFromTray());
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("Exit", null, (s, e) => ExitApplication());

            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void ApplyWindowTheme(string theme)
        {
            ThemeManager.ApplyTheme(theme);

            if (RootShadow != null)
            {
                bool isLight = ThemeManager.NormalizeTheme(theme) == ThemeManager.LightTheme;
                RootShadow.Opacity = isLight ? 0.22 : 0.55;
                RootShadow.BlurRadius = isLight ? 18 : 22;
                RootShadow.ShadowDepth = isLight ? 3 : 4;
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            HideToTray();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            HideToTray();
        }

        private void ExitApp_Click(object sender, RoutedEventArgs e)
        {
            ExitApplication();
        }

        private void GitHubButton_Click(object sender, RoutedEventArgs e)
        {
            OpenUrl(GitHubUrl);
        }

        private void DonateButton_Click(object sender, RoutedEventArgs e)
        {
            OpenUrl(DonateUrl);
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Could not open link:\n{url}\n\n{ex.Message}",
                    "AmazePTT",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        public void HideToTray()
        {
            Hide();
            if (_notifyIcon != null)
            {
                _notifyIcon.ShowBalloonTip(1500, "AmazePTT", "Running in background. Double click tray icon to restore.", ToolTipIcon.Info);
            }
        }

        public void RestoreFromTray()
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isExplicitExit)
            {
                e.Cancel = true;
                HideToTray();
            }
            else
            {
                _viewModel.ThemeChanged -= ApplyWindowTheme;
                _audioService.RestoreDefaultAudioState();
                _hotkeyService.Dispose();
                _audioService.Dispose();
                if (_notifyIcon != null)
                {
                    _notifyIcon.Visible = false;
                    _notifyIcon.Dispose();
                }
            }
        }

        private void ExitApplication()
        {
            _isExplicitExit = true;
            _audioService.RestoreDefaultAudioState();
            System.Windows.Application.Current.Shutdown();
        }
    }
}
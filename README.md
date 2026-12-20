<div align="center">

# AmazePTT

**Lightweight global Push-to-Talk & microphone control utility for Windows**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0%20WPF-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Version](https://img.shields.io/badge/Version-v1.1-00E5FF?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-00C853?style=for-the-badge)

[![GitHub](https://img.shields.io/badge/GitHub-Adiru3-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Adiru3)
[![Donate](https://img.shields.io/badge/Support-Donate-FF5C8D?style=for-the-badge&logo=githubsponsors&logoColor=white)](https://adiru3.github.io/Donate/)

**English** | [Русский](README.ru.md)

</div>

---

## Overview

<img width="417" height="646" alt="image" src="https://github.com/user-attachments/assets/560f8721-07bd-4ff7-b718-363d9a89ca65" />

**AmazePTT** is a lightweight desktop utility built with **C# / WPF (.NET 8)** and **NAudio** that gives you reliable, system-wide **Push-to-Talk (PTT)** control for any Windows microphone — even while playing fullscreen games.

Unlike app-specific voice chat bindings, AmazePTT controls your Windows audio capture endpoint directly using low-level Win32 hooks, keeping your microphone muted until you hold any of your assigned hotkeys.

---

## Features

- **System-Wide Push-to-Talk** — Uses low-level keyboard (`WH_KEYBOARD_LL`) and mouse (`WH_MOUSE_LL`) hooks to detect PTT keys globally, including inside games.
- **Multi-Key Support** — Assign a primary hotkey plus any number of extra keys. Holding **any** assigned key unmutes the microphone until all held PTT keys are released.
- **Keyboard & Mouse Button Support** — Bind standard keyboard keys as well as **Middle Mouse Button**, **Mouse Button 4 (X1)**, and **Mouse Button 5 (X2)**.
- **Dual Mute Protection** — When idle, AmazePTT sets both Windows endpoint `Mute = true` and `MasterVolumeLevelScalar = 0%`, preventing accidental mic leaks.
- **Fail-Safe Audio Restoration** — Automatically unmutes the microphone and restores its target volume when switching devices, exiting the app, or on unhandled process exit.
- **Device Management** — Pick any active capture device and refresh the list on the fly, with automatic fallback to the Windows default microphone.
- **Volume & Live Level Meter** — Adjust microphone volume (`0%–100%`), view real-time peak levels (`~30 ms` refresh), and scale meter sensitivity with the **Volume Boost (Gain)** slider (`+0.0` to `+20.0 dB`).
- **System Tray Integration** — Minimize or close directly to the tray, double-click the tray icon to restore, or quit cleanly via the context menu or **Exit App** button.
- **Windows Autostart** — Optional registry startup (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`) and **Start minimized to System Tray** toggle.
- **Persistent Settings** — Automatically saves configuration to `%AppData%\AmazePTT\config.json`.
- **Modern Dark UI** — Compact frameless dark-themed window with quick **GitHub** and **Donate** buttons built right in.

---

## Quick Start

1. Launch `AmazePTT.exe`.
2. Select your microphone in **Microphone Device** (click **🔄** to refresh if you plug in a new device).
3. Click the main hotkey button under **Push-to-Talk Hotkeys** and press the key or supported mouse button you want to use.
4. Click **▼ Manage / Add More Keys** to add extra hotkeys or remove existing ones.
5. Set your desired **Microphone Volume** (`0%–100%`) and optional **Volume Boost (Gain)** meter scaling (`0` to `+20 dB`).
6. *(Optional)* Enable **Start automatically with Windows (Registry)** and/or **Start minimized to System Tray**.
7. Minimize or close the window — AmazePTT keeps running quietly in the System Tray. To close completely and restore your microphone, click **Exit App** or right-click the tray icon and choose **Exit**.

---

## Configuration

Settings are automatically stored at:

```text
%AppData%\AmazePTT\config.json
```

Default configuration:

```json
{
  "SelectedDeviceId": "",
  "PttKeyCode": 32,
  "PttKeyCodes": [32],
  "MicrophoneVolume": 1.0,
  "VolumeBoostDb": 0.0,
  "AutoStartWithWindows": false,
  "StartMinimized": false,
  "MuteWhenKeyReleased": true
}
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `SelectedDeviceId` | `string` | `""` | Windows MMDevice endpoint ID of the selected microphone |
| `PttKeyCode` | `int` | `32` (`Space`) | Legacy primary virtual-key code (kept synced with `PttKeyCodes[0]`) |
| `PttKeyCodes` | `int[]` | `[32]` | List of assigned PTT virtual-key codes |
| `MicrophoneVolume` | `float` | `1.0` | Target microphone volume scalar (`0.0` – `1.0`) |
| `VolumeBoostDb` | `float` | `0.0` | Peak meter boost scaling in dB (`0.0` – `20.0`) |
| `AutoStartWithWindows` | `bool` | `false` | Adds/removes AmazePTT in Windows startup registry |
| `StartMinimized` | `bool` | `false` | Starts hidden in the System Tray |
| `MuteWhenKeyReleased` | `bool` | `true` | Mutes microphone automatically when PTT keys are released |

---

## Requirements

- **OS:** Windows 10 / Windows 11 (x64)
- **Build from source:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Build from Source

Clone the repository and navigate into the project folder:

```powershell
git clone <your-repo-url>
cd AmazePTT
```

### Standard Build

```powershell
dotnet build -c Release
```

### Self-Contained Single-File Executable (`win-x64`)

No .NET runtime installation required on the target PC:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ./publish
```

The standalone executable will be generated at `publish/AmazePTT.exe`.

### Framework-Dependent Build (smaller size)

Requires the .NET 8 Desktop Runtime on the target machine:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=false -o ./publish_light
```

---

## Project Structure

```text
AmazePTT/
├── .github/
│   ├── workflows/
│   │   └── build.yml              # CI workflow (builds win-x64 single-file exe)
│   └── FUNDING.yml                # GitHub Sponsor button configuration
├── Helpers/
│   └── KeyNameMapper.cs           # Virtual-key code to readable name mapper
├── Models/
│   ├── AppSettings.cs             # Persistent JSON configuration model
│   ├── AudioDeviceItem.cs         # Audio capture device view model item
│   └── PttKeyItem.cs              # Assigned PTT hotkey item
├── Services/
│   ├── AudioService.cs            # NAudio MMDevice control, dual-mute & peak meter
│   ├── IAudioService.cs
│   ├── AutostartService.cs        # Windows Registry Run key management
│   ├── IAutostartService.cs
│   ├── ConfigService.cs           # JSON load/save in %AppData%\AmazePTT
│   ├── IConfigService.cs
│   ├── GlobalHotkeyService.cs     # Low-level Win32 keyboard & mouse hooks
│   └── IGlobalHotkeyService.cs
├── ViewModels/
│   ├── MainViewModel.cs           # MVVM state, commands & event orchestration
│   └── RelayCommand.cs            # ICommand implementation
├── AmazePTT.csproj                # .NET 8 WPF project configuration & metadata
├── App.xaml / App.xaml.cs         # Application entry point
├── AssemblyInfo.cs                # WPF theme attributes
├── AudioLevelToWidthConverter.cs  # Peak meter value-to-pixel converter
├── MainWindow.xaml / .xaml.cs     # Dark glass UI, tray icon & external links
├── .gitattributes
├── .gitignore
├── LICENSE
├── README.md
└── README.ru.md
```

---

## Tech Stack

- **Framework:** .NET 8 (`net8.0-windows`)
- **UI:** WPF (plus `System.Windows.Forms.NotifyIcon` for System Tray support)
- **Audio API:** [NAudio](https://github.com/naudio/NAudio) `2.3.0` (`CoreAudioApi` / WASAPI)
- **Input Handling:** Win32 Low-Level Hooks (`SetWindowsHookEx` — `WH_KEYBOARD_LL`, `WH_MOUSE_LL`)
- **Architecture:** MVVM (`MainViewModel` + service interfaces)

---

## Notes & Troubleshooting

- **PTT not triggering inside an elevated app or game:** Windows blocks low-level hooks from non-elevated processes targeting administrator windows. Run `AmazePTT.exe` as **Administrator** if needed.
- **Supported mouse buttons:** The global mouse hook captures **Middle Mouse Button**, **Mouse 4 (X1)**, and **Mouse 5 (X2)**. Left and right mouse buttons are intentionally not intercepted so normal clicking is never disrupted.
- **Volume Boost slider:** Currently applies linear dB scaling (`10^(dB/20)`) to the **Audio Level Meter** display. Microphone output volume itself is controlled by the **Microphone Volume** slider (`0%–100%`) via Windows Core Audio.
- **Exiting safely:** Always use **Exit App** (or the tray **Exit** menu item) to shut down AmazePTT cleanly so your microphone is automatically unmuted and restored.

---

## Author & Support

Developed by **Adiru3**. If you find AmazePTT useful, consider checking out my other projects or supporting development:

- **GitHub:** [https://github.com/Adiru3](https://github.com/Adiru3)
- **Donate:** [https://adiru3.github.io/Donate/](https://adiru3.github.io/Donate/)

---

## License

This project is licensed under the [MIT License](LICENSE).

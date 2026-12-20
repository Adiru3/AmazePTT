<div align="center">

# AmazePTT

**Лёгкая утилита глобального Push-to-Talk и управления микрофоном для Windows**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0%20WPF-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Version](https://img.shields.io/badge/Version-v1.1-00E5FF?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-00C853?style=for-the-badge)

[![GitHub](https://img.shields.io/badge/GitHub-Adiru3-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Adiru3)
[![Donate](https://img.shields.io/badge/Поддержать-Donate-FF5C8D?style=for-the-badge&logo=githubsponsors&logoColor=white)](https://adiru3.github.io/Donate/)

[English](README.md) | **Русский**

</div>

---

## О проекте

**AmazePTT** — это лёгкое настольное приложение на **C# / WPF (.NET 8)** и **NAudio**, обеспечивающее надёжный системный **Push-to-Talk (PTT)** для любого микрофона в Windows — в том числе в полноэкранных играх.

В отличие от встроенных биндов в отдельных программах, AmazePTT напрямую управляет аудиоустройством записи Windows через низкоуровневые хуки Win32: микрофон остаётся выключенным, пока вы не зажмёте любую из назначенных клавиш.

---

## Возможности

- **Глобальный Push-to-Talk** — использует низкоуровневые хуки клавиатуры (`WH_KEYBOARD_LL`) и мыши (`WH_MOUSE_LL`), работая поверх любых окон и игр.
- **Поддержка нескольких клавиш (Multi-Key)** — можно задать основную клавишу и любое количество дополнительных. Удержание **любой** из них включает микрофон.
- **Клавиатура и кнопки мыши** — поддерживаются клавиши клавиатуры, а также **средняя кнопка мыши**, **Mouse Button 4 (X1)** и **Mouse Button 5 (X2)**.
- **Двойная защита от случайной передачи (Dual Mute)** — в режиме ожидания выставляется одновременно системный `Mute = true` и `MasterVolumeLevelScalar = 0%`.
- **Безопасное восстановление микрофона** — при смене устройства, выходе из приложения или аварийном завершении процесса микрофон автоматически размьючивается с возвратом целевой громкости.
- **Выбор устройства записи** — переключение между активными микрофонами, обновление списка в один клик и автоматический выбор устройства по умолчанию.
- **Громкость и живой индикатор уровня** — настройка громкости микрофона (`0%–100%`), отображение пикового уровня в реальном времени (`~30 мс`) и масштабирование индикатора через **Volume Boost (Gain)** (`+0.0` … `+20.0 dB`).
- **Работа в системном трее** — сворачивание и закрытие окна в трей, восстановление двойным кликом, контекстное меню (**Open AmazePTT** / **Exit**).
- **Автозапуск с Windows** — добавление в реестр (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`) и опция запуска сразу свёрнутым в трей.
- **Автосохранение настроек** — конфигурация хранится в `%AppData%\AmazePTT\config.json`.
- **Тёмный интерфейс** — компактное безрамочное окно со встроенными кнопками **GitHub** и **Donate**.

---

## Быстрый старт

1. Запустите `AmazePTT.exe`.
2. Выберите микрофон в разделе **Microphone Device** (кнопка **🔄** обновляет список устройств).
3. Нажмите на кнопку текущей клавиши в блоке **Push-to-Talk Hotkeys** и нажмите нужную клавишу или поддерживаемую кнопку мыши.
4. Откройте **▼ Manage / Add More Keys**, чтобы добавить дополнительные клавиши или удалить лишние.
5. Настройте **Microphone Volume** (`0%–100%`) и, при желании, масштаб индикатора **Volume Boost (Gain)** (`0` – `+20 dB`).
6. *(Необязательно)* Включите **Start automatically with Windows (Registry)** и/или **Start minimized to System Tray**.
7. Сверните или закройте окно — AmazePTT продолжит работу в трее. Для полного выхода с восстановлением микрофона нажмите **Exit App** или выберите **Exit** в меню значка в трее.

---

## Конфигурация

Файл настроек создаётся и обновляется автоматически по пути:

```text
%AppData%\AmazePTT\config.json
```

Пример настроек по умолчанию:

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

| Параметр | Тип | По умолчанию | Описание |
| --- | --- | --- | --- |
| `SelectedDeviceId` | `string` | `""` | Идентификатор устройства записи Windows (MMDevice ID) |
| `PttKeyCode` | `int` | `32` (`Space`) | Основной код клавиши (для совместимости; синхронизируется с `PttKeyCodes[0]`) |
| `PttKeyCodes` | `int[]` | `[32]` | Список виртуальных кодов клавиш PTT |
| `MicrophoneVolume` | `float` | `1.0` | Целевая громкость микрофона (`0.0` – `1.0`) |
| `VolumeBoostDb` | `float` | `0.0` | Коэффициент усиления шкалы индикатора в дБ (`0.0` – `20.0`) |
| `AutoStartWithWindows` | `bool` | `false` | Включает или отключает автозапуск через реестр Windows |
| `StartMinimized` | `bool` | `false` | Запускать приложение сразу свёрнутым в трей |
| `MuteWhenKeyReleased` | `bool` | `true` | Автоматически отключать микрофон при отпускании клавиши PTT |

---

## Требования

- **ОС:** Windows 10 / Windows 11 (x64)
- **Для сборки из исходников:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Сборка из исходников

Клонируйте репозиторий и перейдите в папку проекта:

```powershell
git clone <url-вашего-репозитория>
cd AmazePTT
```

### Обычная сборка

```powershell
dotnet build -c Release
```

### Автономный один файл (`win-x64`)

Не требует установленного .NET Runtime на целевом ПК:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ./publish
```

Готовый файл появится по пути `publish/AmazePTT.exe`.

### Облегчённая сборка (framework-dependent)

Требует установленного .NET 8 Desktop Runtime:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=false -o ./publish_light
```

---

## Структура проекта

```text
AmazePTT/
├── .github/
│   ├── workflows/
│   │   └── build.yml              # GitHub Actions (сборка win-x64 single-file exe)
│   └── FUNDING.yml                # Кнопка Sponsor на GitHub
├── Helpers/
│   └── KeyNameMapper.cs           # Преобразование кодов клавиш в читаемые названия
├── Models/
│   ├── AppSettings.cs             # Модель JSON-настроек
│   ├── AudioDeviceItem.cs         # Модель аудиоустройства
│   └── PttKeyItem.cs              # Модель назначенной клавиши PTT
├── Services/
│   ├── AudioService.cs            # Работа с NAudio, dual-mute и индикатор уровня
│   ├── IAudioService.cs
│   ├── AutostartService.cs        # Управление автозапуском в реестре Windows
│   ├── IAutostartService.cs
│   ├── ConfigService.cs           # Чтение и сохранение %AppData%\AmazePTT\config.json
│   ├── IConfigService.cs
│   ├── GlobalHotkeyService.cs     # Низкоуровневые хуки клавиатуры и мыши Win32
│   └── IGlobalHotkeyService.cs
├── ViewModels/
│   ├── MainViewModel.cs           # Логика MVVM, команды и обработка событий
│   └── RelayCommand.cs            # Реализация ICommand
├── AmazePTT.csproj                # Конфигурация и метаданные проекта .NET 8 WPF
├── App.xaml / App.xaml.cs         # Точка входа приложения
├── AssemblyInfo.cs                # Параметры тем WPF
├── AudioLevelToWidthConverter.cs  # Конвертер уровня звука в ширину индикатора
├── MainWindow.xaml / .xaml.cs     # Интерфейс, трей и кнопки GitHub / Donate
├── .gitattributes
├── .gitignore
├── LICENSE
├── README.md
└── README.ru.md
```

---

## Технологии

- **Платформа:** .NET 8 (`net8.0-windows`)
- **Интерфейс:** WPF (+ `System.Windows.Forms.NotifyIcon` для системного трея)
- **Аудио:** [NAudio](https://github.com/naudio/NAudio) `2.3.0` (`CoreAudioApi` / WASAPI)
- **Перехват ввода:** Win32 Low-Level Hooks (`SetWindowsHookEx` — `WH_KEYBOARD_LL`, `WH_MOUSE_LL`)
- **Архитектура:** MVVM (`MainViewModel` + интерфейсы сервисов)

---

## Примечания и решение проблем

- **PTT не срабатывает в игре/программе, запущенной от имени администратора:** Windows не передаёт события из окон с повышенными правами в обычный процесс. Запустите `AmazePTT.exe` от имени **администратора**.
- **Поддерживаемые кнопки мыши:** перехватываются **средняя кнопка мыши**, **Mouse 4 (X1)** и **Mouse 5 (X2)**. Левая и правая кнопки мыши намеренно не перехватываются.
- **Слайдер Volume Boost (Gain):** применяет масштабирование в дБ (`10^(dB/20)`) к отображению на шкале **Audio Level Meter**. Фактическая громкость микрофона задаётся слайдером **Microphone Volume** (`0%–100%`) через Windows Core Audio.
- **Корректное завершение:** закрывайте программу кнопкой **Exit App** или пунктом **Exit** в меню трея, чтобы микрофон гарантированно вернулся в обычное состояние.

---

## Автор и поддержка

Автор проекта — **Adiru3**. Если AmazePTT оказался полезным, загляните в другие проекты или поддержите разработку:

- **GitHub:** [https://github.com/Adiru3](https://github.com/Adiru3)
- **Донат:** [https://adiru3.github.io/Donate/](https://adiru3.github.io/Donate/)

---

## Лицензия

Проект распространяется под лицензией [MIT](LICENSE).

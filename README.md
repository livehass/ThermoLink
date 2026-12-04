# ThermoLink

<p align="center">
  <img src="ThermoLink/assets/thermolink-logo.svg" alt="ThermoLink Logo" width="420" />
</p>

<p align="center">
  <b>Open-source hardware monitoring and USB HID display control for digital CPU coolers.</b>
</p>

<p align="center">
  <a href="https://github.com/livehass/ThermoLink/actions/workflows/build.yml">
  <img src="https://github.com/livehass/ThermoLink/actions/workflows/build.yml/badge.svg?branch=main" alt="Build and Test" />
</a>
  <img src="https://img.shields.io/badge/tests-45%20passed%20locally-brightgreen?style=flat-square" alt="45 tests passed locally" />
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/C%23-language-239120?style=flat-square" alt="C sharp" />
  <img src="https://img.shields.io/badge/platform-Windows-0078D4?style=flat-square" alt="Windows" />
  <a href="LICENSE.txt"><img src="https://img.shields.io/badge/license-Apache%202.0-blue?style=flat-square" alt="Apache 2.0 License" /></a>
  <img src="https://img.shields.io/badge/development-v0.1.2-orange?style=flat-square" alt="Development version 0.1.2" />
</p>

## Overview

**ThermoLink** is a Windows application written in C# and .NET 10 that reads real CPU temperatures and sends them to compatible digital cooler displays over USB HID.

Originally developed for the **Husky Glacier**, ThermoLink aims to provide a lightweight, open-source alternative to vendor utilities such as `SendTemp`, with an extensible architecture for additional display controllers.

The project is under active development. The current development version is **0.1.2**.

## Features

- Automatic detection of supported USB HID controllers.
- Real-time CPU temperature monitoring through LibreHardwareMonitor.
- Priority-based temperature sensor selection for AMD and Intel sensor names.
- Modular display driver architecture.
- USB descriptor extraction and commercial cooler profile selection.
- Automatic reconnection after supported USB communication failures.
- Persistent JSON configuration and configurable monitoring intervals.
- Structured logging with Serilog and rolling log files.
- Graceful shutdown with `Ctrl+C`.
- Automated tests with xUnit.

## Hardware compatibility

| Cooler | USB VID:PID | Status |
| --- | --- | --- |
| Husky Glacier | `AA88:8666` | Validated on physical hardware |
| Rise Mode Aura Ice | `AA88:8666` | Candidate — not validated in ThermoLink |
| Other Mingyan controllers | `AA88:8667` / `AA88:8668` | Experimental — opt-in only |

The Husky Glacier was tested with an **AMD Ryzen 5 7600** using the `Core (Tctl/Tdie)` temperature sensor. Intel sensor selection is implemented but has not been validated on physical Intel hardware.

Different commercial coolers may expose identical USB descriptors. ThermoLink therefore distinguishes controller detection from commercial model identification and allows users to select a model manually.

### Verified USB protocol

| Property | Value |
| --- | --- |
| Controller | Mingyan Technology (firmware descriptor) |
| Transport | USB HID |
| Vendor ID | `0xAA88` |
| Product ID | `0x8666` |
| USB revision | `1.0` |
| Output report length | 11 bytes |

The validated report uses byte 0 as report ID (`0x00`), byte 1 as the rounded CPU temperature (clamped to 0–99), and zeros in the remaining bytes. This protocol has been validated on the Husky Glacier only.

## Getting started

### Requirements

- Windows and the .NET 10 SDK (for building from source).
- Administrator privileges for hardware monitoring.
- PawnIO installed and available when required by LibreHardwareMonitor.
- A compatible USB HID cooler display.
- Close competing vendor software such as `SendTemp` before running ThermoLink.

### Build and run

Open PowerShell as Administrator:

```powershell
git clone https://github.com/livehass/ThermoLink.git
cd ThermoLink
dotnet restore .\ThermoLink.slnx
dotnet build .\ThermoLink.slnx
dotnet run --project .\ThermoLink\ThermoLink.csproj
```

### Select your cooler

```powershell
dotnet run --project .\ThermoLink\ThermoLink.csproj -- --model=husky-glacier
```

The selected profile is saved and reused on subsequent launches. To return to automatic identification, use `--model=auto`.

| CLI argument | Description |
| --- | --- |
| `--model=husky-glacier` | Select and save the Husky Glacier profile. |
| `--model=rise-mode-aura-ice` | Select the unverified Rise Mode profile. |
| `--model=auto` | Clear the manual selection. |
| `--experimental` | Enable experimental controller IDs for this run. |
| `--reset-settings` | Restore default configuration and start monitoring. |

Press `Ctrl+C` to stop monitoring.

## Configuration and logging

User settings are stored in `%LOCALAPPDATA%\ThermoLink\appsettings.json`:

```json
{
  "selectedModel": "husky-glacier",
  "updateIntervalMs": 1000,
  "reconnectIntervalMs": 3000
}
```

- Update interval: 500–1,000 ms.
- Reconnection interval: 1,000–60,000 ms.
- Logs: `%LOCALAPPDATA%\ThermoLink\logs`.
- Log rotation: daily or at the 5 MiB size limit, retaining up to seven files.

Configuration changes require restarting the application. The example above uses the Husky Glacier profile; the default profile is `null` (automatic identification).

## Architecture

```mermaid
flowchart TD
    A[Program] --> B[MonitorService]
    A --> C[SettingsService]
    A --> D[LoggingService]
    B --> E[TemperatureService]
    E --> F[CpuTemperatureSelector]
    B --> G[DeviceManager]
    G --> H[ICoolerDisplay]
    H --> I[MingyanDisplay]
    B --> J[DeviceIdentifier]
    J --> K[DeviceRegistry]
    I --> L[USB HID Display]
    E --> M[LibreHardwareMonitor]
```

The architecture separates hardware access, sensor selection, commercial device identification, application settings and monitoring. New display drivers can implement `ICoolerDisplay` without rewriting the monitoring loop.

## Project structure

```text
ThermoLink/
├── ThermoLink/
│   ├── Devices/
│   ├── Interfaces/
│   ├── Models/
│   ├── Services/
│   ├── assets/
│   ├── Program.cs
│   └── ThermoLink.csproj
├── ThermoLink.Tests/
│   ├── Services/
│   └── ThermoLink.Tests.csproj
├── ThermoLink.slnx
├── LICENSE.txt
└── README.md
```

## Automated testing

The current test suite contains 45 test cases. All 45 passed during local validation of v0.1.1.

| Test area | Cases |
| --- | ---: |
| CPU sensor priorities | 16 |
| Device identification | 8 |
| Device registry | 6 |
| Settings validation and persistence | 15 |
| **Total** | **45** |

```powershell
dotnet test .\ThermoLink.slnx
```

To collect code coverage:

```powershell
dotnet test .\ThermoLink.slnx --collect:"XPlat Code Coverage"
```

These tests do not require physical cooler hardware. The local pass rate is not a measurement of code coverage; physical USB communication and recovery still require dedicated validation. Continuous integration is implemented using GitHub Actions, with automated builds, tests and code coverage reports.

## Technology stack

| Component | Technology |
| --- | --- |
| Language and runtime | C# / .NET 10 |
| USB communication | HidSharp |
| Hardware monitoring | LibreHardwareMonitorLib / PawnIO |
| Logging | Serilog / Serilog.Sinks.File |
| Configuration | System.Text.Json |
| Testing | xUnit / Coverlet |
| Version control | Git / GitHub |

## Current limitations

- Windows-only application requiring administrator privileges.
- Only the Husky Glacier has been validated on physical cooler hardware.
- One active cooler connection at a time.
- Commercial model identification is limited by USB descriptor availability.
- Automatic reconnection is implemented; real USB failure recovery still needs further validation.
- No graphical interface or installer yet.
- Fan and pump speed control are outside the current scope.

## Roadmap

- [x] USB HID temperature display communication.
- [x] Modular driver architecture and controller detection.
- [x] Priority-based CPU sensor selection.
- [x] Automatic reconnection implementation.
- [x] USB metadata and commercial cooler profiles.
- [x] Persistent configuration and structured logging.
- [x] Automated core service tests with xUnit.
- [x] GitHub Actions continuous integration and code coverage reporting.
- [ ] Automated USB failure and reconnection tests.
- [ ] WPF graphical interface with MVVM.
- [ ] System tray integration and startup options.
- [ ] Performance benchmarks and additional device support.
- [ ] Public stable release and installer.

## Contributing

Issues, hardware compatibility reports and pull requests are welcome. When reporting a new cooler, please include its commercial model, VID/PID, output report length and observed behavior. Avoid claiming hardware compatibility without validation.

Use focused feature branches, run the automated tests and describe the changes and validation steps in your pull request.

## Acknowledgements

Thanks to the open-source projects [HidSharp](https://github.com/IntergatedCircuits/HidSharp), [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor), [Serilog](https://github.com/serilog/serilog) and [xUnit](https://github.com/xunit/xunit). Related protocol research includes [cpu-cooler-rs](https://github.com/martiniano/cpu-cooler-rs), [cpu-cooler](https://github.com/martiniano/cpu-cooler) and [Vizzor](https://github.com/thegodKoDDa/vizzor).

## License

ThermoLink is licensed under the [Apache License 2.0](LICENSE.txt).

This project is independent and is not affiliated with the cooler manufacturers mentioned above.

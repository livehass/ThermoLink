# ThermoLink

<p align="center">
  <b>English</b> · <a href="README.pt-BR.md">Português (Brasil)</a>
</p>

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


<p align="center">
  <a href="https://github.com/livehass/ThermoLink/releases">
    <img src="https://img.shields.io/badge/Download-ThermoLink-0078D4?style=for-the-badge&logo=windows&logoColor=white" alt="Download ThermoLink" />
  </a>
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

## Hardware Compatibility

ThermoLink targets digital CPU cooler displays based on compatible USB HID controllers. Only the Husky Glacier has been physically validated with ThermoLink. Other models below are candidates for community testing, not guaranteed compatible devices.

| Preview | Cooler | USB VID:PID | Status |
| :---: | --- | --- | --- |
| <a href="https://www.magazineluiza.com.br/water-cooler-husky-glacier-iluminacao-argb-240mm-amd-e-intel-preto-hwt600pt/p/kd3989bk2c/in/waco/?seller_id=kabum"><img src="https://images3.kabum.com.br/produtos/fotos/593863/water-cooler-husky-glacier-iluminacao-argb-240mm-amd-e-intel-preto-hwt600pt_1778609645_gg.jpg" width="64" alt="Husky Glacier" /></a> | **Husky Glacier** | `AA88:8666` | 🟢 **Tested & Working** |
| <img src="https://images.tcdn.com.br/img/img_prod/313499/water_cooler_rise_mode_aura_ice_argb_240mm_branco_rm_wai_02_argb_19644_3_88e49dfa8add0e8fe5d287861fd45cda.jpg" width="64" alt="Rise Mode Aura Ice White" /> | [Rise Mode Aura Ice White (240/360 mm)](https://www.risemode.com/water-cooler) | `AA88:8666` candidate | 🟡 Not Tested Yet |
| <img src="https://images1.kabum.com.br/produtos/fotos/495961/water-cooler-rise-mode-aura-ice-black-argb-360mm-amd-intel-preto-rm-waib-06-argb_1713870860_gg.jpg" width="64" alt="Rise Mode Aura Ice Black" /> | [Rise Mode Aura Ice Black (240/360 mm)](https://www.risemode.com/water-cooler) | To verify | 🟡 Not Tested Yet |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc120-bk015.jpg" width="64" alt="Mancer Mystic G1 120 Black" /> | [Mancer Mystic G1 120 mm Black](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-120mm-preto-mcr-mtc120-bk01) | To verify | 🟡 Not Tested Yet |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc120-wh01.jpg" width="64" alt="Mancer Mystic G1 120 White" /> | [Mancer Mystic G1 120 mm White](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-120mm-branco-mcr-mtc120-wh01) | To verify | 🟡 Not Tested Yet |
| <img src="https://static.doocacommerce.com.br/chipbyte/product/water-cooler-mancer-mystic-g1-preto-240mm-display-lcd-argb-mcr-mtc240-bk01-1763989792178_1000x1000%2Bfill_ffffff.jpg" width="64" alt="Mancer Mystic G1 240 Black" /> | [Mancer Mystic G1 240 mm Black](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-240mm-preto-mcr-mtc240-bk01) | To verify | 🟡 Not Tested Yet |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc240-wh0115.jpg" width="64" alt="Mancer Mystic G1 240 White" /> | [Mancer Mystic G1 240 mm White](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-240mm-branco-mcr-mtc240-wh01) | To verify | 🟡 Not Tested Yet |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc360-bk012.jpg" width="64" alt="Mancer Mystic G1 360 Black" /> | [Mancer Mystic G1 360 mm Black](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-360mm-preto-mcr-mtc360-bk01) | To verify | 🟡 Not Tested Yet |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc360-wh01.jpg" width="64" alt="Mancer Mystic G1 360 White" /> | [Mancer Mystic G1 360 mm White](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-360mm-branco-mcr-mtc360-wh01) | To verify | 🟡 Not Tested Yet |
| — | SuperFrame Digital OEM (model to be confirmed) | To verify | 🟡 Not Tested Yet |
| — | Alseye Digital OEM (model to be confirmed) | To verify | 🟡 Not Tested Yet |

### USB Controller Support

| USB VID:PID | Status |
| --- | --- |
| `AA88:8666` | 🟢 Validated on Husky Glacier |
| `AA88:8667` | 🟠 Experimental — opt-in only |
| `AA88:8668` | 🟠 Experimental — opt-in only |

The Husky Glacier was tested on an AMD Ryzen 5 7600 using the `Core (Tctl/Tdie)` sensor. Intel sensor selection is implemented but has not been validated on physical Intel hardware.

> **Important:** Similar display appearance does not establish protocol compatibility. Commercial models may share USB identifiers, and different revisions of the same model may use different controllers. Product photos are illustrative. A model listed here is not necessarily available as a selectable profile in the application.

### Verified USB protocol

| Property | Value |
| --- | --- |
| Controller manufacturer descriptor | `铭研科技` (Mingyan Technology) |
| USB product descriptor | `温度显示HID设备` (Temperature Display HID Device) |
| Transport | USB HID |
| Vendor ID | `0xAA88` |
| Product ID | `0x8666` |
| USB revision | `1.0` |
| Output report length | 11 bytes |

The validated output report uses byte 0 as the report ID (`0x00`), byte 1 as the rounded CPU temperature (clamped to 0–99), and zeros in the remaining bytes. This report has been physically validated on the Husky Glacier only.

### Help expand compatibility

If you own a listed or similar digital cooler, please [open a hardware compatibility issue](https://github.com/livehass/ThermoLink/issues/new) with the exact commercial model, USB VID/PID, USB descriptors, output report length and observed display behavior. Please do not report untested models as working.

Related protocol research: [Vizzor](https://github.com/thegodKoDDa/vizzor), [cpu-cooler-rs](https://github.com/martiniano/cpu-cooler-rs) and [cpu-cooler](https://github.com/martiniano/cpu-cooler). Product images link to or originate from the respective retailers; they do not establish USB compatibility.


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

### Get involved

- [Good First Issues](https://github.com/livehass/ThermoLink/issues?q=is%3Aissue+is%3Aopen+label%3A%22good+first+issue%22)
- [Help Wanted](https://github.com/livehass/ThermoLink/issues?q=is%3Aissue+is%3Aopen+label%3A%22help+wanted%22)
- [All Open Issues](https://github.com/livehass/ThermoLink/issues)

New contributors are welcome!


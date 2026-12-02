# ThermoLink

<p align="center">
  <img src="ThermoLink/assets/thermolink-logo.svg" alt="ThermoLink Logo" width="420" />
</p>

<p align="center">
  <b>Open-source hardware monitor and universal USB HID display controller for digital CPU coolers.</b>
</p>

---

## Overview

**ThermoLink** is a Windows application written in **C#** and **.NET 10** that reads real CPU temperature data and sends it to compatible **digital cooler displays** over **USB HID**.

The project started with support for the **Husky Glacier** cooler and is being designed to support other coolers that use the same or similar digital display controllers.

The main goal is to provide a lightweight, open-source alternative to vendor software such as `SendTemp`.

---

## Current Status

### Working features
- Detects the cooler via USB HID
- Opens the display device successfully
- Sends temperature data to the display
- Reads real CPU temperature using LibreHardwareMonitor
- Displays real-time CPU temperature on the cooler display
- Works on Windows
- Verified on real hardware with **Husky Glacier**

### Current limitations
- Requires **Administrator** privileges
- The original vendor software (such as `SendTemp`) must be closed before running ThermoLink
- Currently tested only with **Husky Glacier**
- No graphical interface yet
- No automatic device reconnection yet
- No installer yet

---

## Verified Hardware

### Confirmed working
- **Husky Glacier**
  - Vendor ID: `0xAA88`
  - Product ID: `0x8666`
  - HID Output Report Length: `11 bytes`

### Planned / likely compatible
These devices may use the same Mingyan-family digital display controller, but are **not yet validated in this project**:

- Rise Mode Aura Ice 240
- Rise Mode Aura Ice 360
- SuperFrame Digital OEM
- Alseye Digital OEM

---

## Technology Stack

- **Language:** C#
- **Framework:** .NET 10
- **USB HID Communication:** HidSharp
- **Hardware Monitoring:** LibreHardwareMonitorLib
- **CPU Sensor Access:** PawnIO (through LibreHardwareMonitor)
- **IDE:** Visual Studio
- **Target OS:** Windows

---

## Project Structure

```text
ThermoLink/
├── ThermoLink.slnx
├── ThermoLink/
│   ├── ThermoLink.csproj
│   ├── Program.cs
│   ├── Services/
│   │   └── TemperatureService.cs
│   ├── Interfaces/
│   ├── Devices/
│   └── assets/
│       └── thermolink-logo.svg
├── LICENSE.txt
└── README.md
# Third-party notices

ThermoLink's own source code is licensed under Apache-2.0. Third-party components retain their respective licenses, copyrights and other applicable terms. The Apache license for ThermoLink does not supersede those terms. See the accompanying `licenses/` directory for license texts and notices.
This inventory applies to the Windows x64 framework-dependent distribution. The .NET Desktop Runtime is installed separately using Microsoft's official installer when required. Components obtained through NuGet are distributed without intentional modifications to their binaries. Recheck the manifest and notices whenever dependencies change. Components obtained through NuGet are distributed without intentional modifications to their binaries.

## Components covered by MPL-2.0

The corresponding upstream source revisions declared by the packages are listed below. Source archives for these revisions should also accompany the binary release in `ThermoLink-ThirdParty-Sources.zip`. Recipients may obtain these sources without charge under MPL-2.0. The license texts and available upstream notices are in `licenses/`.

| Component | Version | Corresponding source |
| --- | --- | --- |
| BlackSharp.Core | 1.0.7 | [Source at c70b735c6cec](https://github.com/Blacktempel/BlackSharp/tree/c70b735c6cec123ee8a046ac4a0bc6c606f52cf0) |
| DiskInfoToolkit | 1.1.2 | [Source at 25319eae5781](https://github.com/Blacktempel/DiskInfoToolkit/tree/25319eae5781e75bcf141e844ceab2afe94d40ea) |
| LibreHardwareMonitorLib | 0.9.6 | [Source at 3d331e3370ef](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/tree/3d331e3370efb858411f19511373eff65a218701) |
| RAMSPDToolkit-NDD | 1.4.2 | [Source at 3b47b960e083](https://github.com/Blacktempel/RAMSPDToolkit/tree/3b47b960e0830fef344624ad5e389675d5f0a1ce) |

## PawnIO modules and driver

LibreHardwareMonitor 0.9.6 includes signed modules from [PawnIO.Modules 0.1.6](https://github.com/namazso/PawnIO.Modules/releases/tag/0.1.6), as documented in its source tree. These modules are governed by their upstream LGPL license terms, included under `licenses/PawnIO.Modules-0.1.6/` and in the LibreHardwareMonitor upstream notices. Corresponding module source is available from [the 0.1.6 tag](https://github.com/namazso/PawnIO.Modules/tree/0.1.6) and should accompany the binary release in the third-party source archive. Recipients retain the modification and reverse-engineering rights provided by the applicable open-source licenses.

The PawnIO driver installer itself is not bundled. It is downloaded separately from its official distributor when needed: https://pawnio.eu/.

## Other components

| Component | Version | License / notices | Project or package |
| --- | --- | --- | --- |
| CommunityToolkit.Mvvm | 8.4.2 | MIT | https://github.com/CommunityToolkit/dotnet |
| HidSharp | 2.6.4 | See original package LICENSE.txt | https://software.seekye.com/hidsharp |
| Mono.Posix.NETStandard | 1.0.0 | See package-declared Mono license document and applicable notices | https://www.nuget.org/packages/Mono.Posix.NETStandard/1.0.0 |
| Serilog | 4.3.0 | Apache-2.0 | https://github.com/serilog/serilog |
| Serilog.Sinks.File | 7.0.0 | Apache-2.0 | https://github.com/serilog/serilog-sinks-file |
| System.IO.Ports | 10.0.3 | MIT and third-party notices | https://www.nuget.org/packages/System.IO.Ports/10.0.3 |
| System.Management | 10.0.2 | MIT and third-party notices | https://www.nuget.org/packages/System.Management/10.0.2 |
| Microsoft.NETCore.App.Runtime.win-x64 | 10.0.15 | MIT and applicable Microsoft terms and notices | https://github.com/dotnet/dotnet/tree/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7 |
| Microsoft.WindowsDesktop.App.Runtime.win-x64 | 10.0.15 | MIT and applicable Microsoft terms and notices | https://github.com/dotnet/dotnet/tree/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7 |

The original documents in `licenses/` include upstream copyright notices and additional third-party acknowledgements. Mono.Posix.NETStandard 1.0.0 declares https://go.microsoft.com/fwlink/?linkid=869050 as its license URL; the linked Mono license document is preserved. Its package does not declare a source commit.

## Microsoft Windows runtime terms

Some Windows-native binaries have additional license terms. See Microsoft's [Windows .NET license information](https://github.com/dotnet/core/blob/main/license-information-windows.md), [.NET Library License](https://dotnet.microsoft.com/en-us/dotnet_library_license.htm) and [Windows SDK license terms](https://learn.microsoft.com/en-us/legal/windows-sdk/license). Those terms are not replaced by the Apache-2.0 license of ThermoLink. The relevant documents are also included in `licenses/`.

## Source availability

The ThermoLink source code and release assets are available at https://github.com/livehass/ThermoLink. For questions about the corresponding third-party source archives or notices, open an issue at https://github.com/livehass/ThermoLink/issues.

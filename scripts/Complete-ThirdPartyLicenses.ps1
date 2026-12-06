# Supplement the locally collected licenses for the audited dependency versions.
# Run from repository root. No elevation required. Downloads documents and source ZIPs only.
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
if (!(Test-Path '.\ThermoLink.slnx') -or !(Test-Path '.\licenses' -PathType Container)) {
    throw 'Run from the repository root after Collect-ThirdPartyLicenses.ps1.'
}
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
function Save-Document([string]$Url, [string]$RelativePath) {
    $destination = Join-Path $root $RelativePath
    New-Item -ItemType Directory -Force (Split-Path $destination -Parent) | Out-Null
    $temp = $destination + '.download'
    try {
        Invoke-WebRequest -UseBasicParsing -Uri $Url -OutFile $temp
        if ((Get-Item $temp).Length -eq 0) { throw "Empty download: $Url" }
        if ($RelativePath -notmatch '\.html$') {
            $head = Get-Content -LiteralPath $temp -TotalCount 5 -ErrorAction Stop | Out-String
            if ($head -match '(?i)<!DOCTYPE html|<html[\s>]') { throw "Unexpected HTML: $Url" }
        }
        Move-Item -LiteralPath $temp -Destination $destination -Force
        Write-Host "Saved $RelativePath"
    } finally {
        if (Test-Path $temp) { Remove-Item -LiteralPath $temp -Force }
    }
}
Save-Document 'https://raw.githubusercontent.com/Blacktempel/BlackSharp/c70b735c6cec123ee8a046ac4a0bc6c606f52cf0/LICENSE' 'licenses/BlackSharp.Core-1.0.7/upstream/LICENSE'
Save-Document 'https://raw.githubusercontent.com/Blacktempel/DiskInfoToolkit/25319eae5781e75bcf141e844ceab2afe94d40ea/LICENSE' 'licenses/DiskInfoToolkit-1.1.2/upstream/LICENSE'
Save-Document 'https://raw.githubusercontent.com/Blacktempel/DiskInfoToolkit/25319eae5781e75bcf141e844ceab2afe94d40ea/THIRD-PARTY-NOTICES' 'licenses/DiskInfoToolkit-1.1.2/upstream/THIRD-PARTY-NOTICES'
Save-Document 'https://raw.githubusercontent.com/LibreHardwareMonitor/LibreHardwareMonitor/3d331e3370efb858411f19511373eff65a218701/LICENSE' 'licenses/LibreHardwareMonitorLib-0.9.6/upstream/LICENSE'
Save-Document 'https://raw.githubusercontent.com/LibreHardwareMonitor/LibreHardwareMonitor/3d331e3370efb858411f19511373eff65a218701/THIRD-PARTY-NOTICES.txt' 'licenses/LibreHardwareMonitorLib-0.9.6/upstream/THIRD-PARTY-NOTICES.txt'
Save-Document 'https://raw.githubusercontent.com/LibreHardwareMonitor/LibreHardwareMonitor/3d331e3370efb858411f19511373eff65a218701/Aga.Controls/license.txt' 'licenses/LibreHardwareMonitorLib-0.9.6/upstream/Aga.Controls/license.txt'
Save-Document 'https://raw.githubusercontent.com/LibreHardwareMonitor/LibreHardwareMonitor/3d331e3370efb858411f19511373eff65a218701/LibreHardwareMonitorLib/Resources/PawnIo/COPYING' 'licenses/LibreHardwareMonitorLib-0.9.6/upstream/LibreHardwareMonitorLib/Resources/PawnIo/COPYING'
Save-Document 'https://raw.githubusercontent.com/LibreHardwareMonitor/LibreHardwareMonitor/3d331e3370efb858411f19511373eff65a218701/LibreHardwareMonitorLib/Resources/PawnIo/README' 'licenses/LibreHardwareMonitorLib-0.9.6/upstream/LibreHardwareMonitorLib/Resources/PawnIo/README'
Save-Document 'https://raw.githubusercontent.com/Blacktempel/RAMSPDToolkit/3b47b960e0830fef344624ad5e389675d5f0a1ce/LICENSE' 'licenses/RAMSPDToolkit-NDD-1.4.2/upstream/LICENSE'
Save-Document 'https://raw.githubusercontent.com/serilog/serilog/726e29c5b172aa8813285be1ad8cc728fd531eab/LICENSE' 'licenses/Serilog-4.3.0/upstream/LICENSE'
Save-Document 'https://raw.githubusercontent.com/serilog/serilog-sinks-file/23c732a8658a0df2a5434fe69b0011800b14f0da/LICENSE' 'licenses/Serilog.Sinks.File-7.0.0/upstream/LICENSE'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7/src/wpf/LICENSE.TXT' 'licenses/Microsoft.WindowsDesktop.App.Runtime.win-x64-10.0.15/upstream/src/wpf/LICENSE.TXT'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7/src/wpf/THIRD-PARTY-NOTICES.TXT' 'licenses/Microsoft.WindowsDesktop.App.Runtime.win-x64-10.0.15/upstream/src/wpf/THIRD-PARTY-NOTICES.TXT'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7/src/winforms/LICENSE.TXT' 'licenses/Microsoft.WindowsDesktop.App.Runtime.win-x64-10.0.15/upstream/src/winforms/LICENSE.TXT'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7/src/winforms/THIRD-PARTY-NOTICES.TXT' 'licenses/Microsoft.WindowsDesktop.App.Runtime.win-x64-10.0.15/upstream/src/winforms/THIRD-PARTY-NOTICES.TXT'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/8e0f8ed2312954727f8919d7d1c2f78b483b4ee7/src/runtime/src/installer/pkg/LICENSE-MSFT.TXT' 'licenses/Microsoft.NETCore.App.Runtime.win-x64-10.0.15/upstream/src/runtime/src/installer/pkg/LICENSE-MSFT.TXT'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/c2435c3e0f46de784341ac3ed62863ce77e117b4/src/runtime/LICENSE.TXT' 'licenses/System.IO.Ports-10.0.3/upstream/src/runtime/LICENSE.TXT'
Save-Document 'https://raw.githubusercontent.com/dotnet/dotnet/44525024595742ebe09023abe709df51de65009b/src/runtime/LICENSE.TXT' 'licenses/System.Management-10.0.2/upstream/src/runtime/LICENSE.TXT'
Save-Document 'https://raw.githubusercontent.com/mono/mono/main/LICENSE' 'licenses/Mono.Posix.NETStandard-1.0.0/MONO-LICENSE.txt'
Save-Document 'https://raw.githubusercontent.com/namazso/PawnIO.Modules/0.1.6/COPYING' 'licenses/PawnIO.Modules-0.1.6/COPYING'
Save-Document 'https://learn.microsoft.com/en-us/legal/windows-sdk/license' 'licenses/Microsoft.WindowsDesktop.App.Runtime.win-x64-10.0.15/Windows-SDK-license.html'

# Keep source archives separate from the executable payload; upload them with the release.
$sourceRoot = Join-Path $root 'artifacts\third-party-sources'
New-Item -ItemType Directory -Force $sourceRoot | Out-Null
function Save-Source([string]$Repo, [string]$Ref, [string]$Name) {
    $destination = Join-Path $sourceRoot ($Name + '.zip')
    $temp = $destination + '.download'
    try {
        Invoke-WebRequest -UseBasicParsing -Uri "https://github.com/$Repo/archive/$Ref.zip" -OutFile $temp
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $archive = [IO.Compression.ZipFile]::OpenRead($temp)
        try { if ($archive.Entries.Count -eq 0) { throw 'Empty source archive.' } }
        finally { $archive.Dispose() }
        Move-Item -LiteralPath $temp -Destination $destination -Force
        Write-Host "Saved source archive: $Name.zip"
    } finally { if (Test-Path $temp) { Remove-Item -LiteralPath $temp -Force } }
}
Save-Source 'Blacktempel/BlackSharp' 'c70b735c6cec123ee8a046ac4a0bc6c606f52cf0' 'BlackSharp.Core-1.0.7'
Save-Source 'Blacktempel/DiskInfoToolkit' '25319eae5781e75bcf141e844ceab2afe94d40ea' 'DiskInfoToolkit-1.1.2'
Save-Source 'LibreHardwareMonitor/LibreHardwareMonitor' '3d331e3370efb858411f19511373eff65a218701' 'LibreHardwareMonitorLib-0.9.6'
Save-Source 'Blacktempel/RAMSPDToolkit' '3b47b960e0830fef344624ad5e389675d5f0a1ce' 'RAMSPDToolkit-NDD-1.4.2'
Save-Source 'namazso/PawnIO.Modules' '0.1.6' 'PawnIO.Modules-0.1.6'
Write-Host 'Supplemental collection complete. Review documents, source archives and Microsoft terms before release.'

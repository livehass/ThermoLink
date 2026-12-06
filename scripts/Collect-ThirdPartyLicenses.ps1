# Run from the ThermoLink repository root. No administrator privileges required.
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$project = Join-Path $root 'ThermoLink.Desktop\obj\project.assets.json'
$published = Join-Path $root 'artifacts\publish\ThermoLink.Desktop.deps.json'
if (!(Test-Path $project) -or !(Test-Path $published)) {
    throw 'Restore and publish ThermoLink.Desktop before collecting licenses.'
}
$assets = Get-Content $project -Raw | ConvertFrom-Json
$deps = Get-Content $published -Raw | ConvertFrom-Json
$roots = @($assets.packageFolders.PSObject.Properties.Name)
$licenseRoot = Join-Path $root 'licenses'
New-Item -ItemType Directory -Force $licenseRoot | Out-Null
$report = New-Object 'System.Collections.Generic.List[string]'
$notes = New-Object 'System.Collections.Generic.List[string]'
$notes.Add('# Third-party notices')
$notes.Add('')
$notes.Add('ThermoLink is licensed under Apache-2.0. Third-party components retain their respective licenses.')
$notes.Add('The accompanying licenses directory contains collected upstream license and notice files.')
$notes.Add('The following inventory is based on the published Windows x64 dependency manifest.')
$notes.Add('')
$notes.Add('REVIEW REQUIRED: verify all source links, notices and missing items before distributing binaries.')
$notes.Add('')
$notes.Add('## Published dependencies')
$notes.Add('')
$knownMpl = @{
    'BlackSharp.Core' = 'https://github.com/Blacktempel/BlackSharp'
    'DiskInfoToolkit' = 'https://github.com/Blacktempel/DiskInfoToolkit'
    'RAMSPDToolkit-NDD' = 'https://github.com/Blacktempel/RAMSPDToolkit'
    'LibreHardwareMonitorLib' = 'https://github.com/LibreHardwareMonitor/LibreHardwareMonitor'
}
# Use the selected target, not the entire cross-platform restore graph.
$target = $deps.targets.PSObject.Properties[$deps.runtimeTarget.name]
if ($null -eq $target) { throw 'Cannot locate selected runtime target in deps.json.' }
foreach ($entry in $target.Value.PSObject.Properties) {
    $key = $entry.Name
    $parts = $key -split '/', 2
    if ($parts.Count -ne 2) { continue }
    $id = $parts[0]
    $version = $parts[1]
    if ($id -match '^ThermoLink(\.Desktop)?$') { continue }
    $library = $deps.libraries.PSObject.Properties[$key]
    if ($null -eq $library) { continue }
    $kind = $library.Value.type
    if ($kind -notin @('package','runtimepack')) { continue }
    $packageId = $id -replace '^runtimepack\.', ''
    $folder = $null
    foreach ($cache in $roots) {
        $candidate = Join-Path $cache ($packageId.ToLowerInvariant() + '\' + $version.ToLowerInvariant())
        if (Test-Path $candidate -PathType Container) { $folder = $candidate; break }
    }
    $dest = Join-Path $licenseRoot ($packageId + '-' + $version)
    New-Item -ItemType Directory -Force $dest | Out-Null
    $notes.Add("### $packageId $version")
    $notes.Add('')
    $report.Add("$packageId $version ($kind)")
    if ($null -eq $folder) {
        $report.Add('  REVIEW: package directory not found in NuGet cache.')
        $notes.Add('License documents: pending review.')
        $notes.Add('')
        continue
    }
    $nuspec = Get-ChildItem $folder -Filter '*.nuspec' -File | Select-Object -First 1
    $license = ''
    $licenseType = ''
    $repo = ''
    $commit = ''
    $url = ''
    if ($nuspec) {
        [xml]$xml = Get-Content $nuspec.FullName -Raw
        $m = $xml.SelectSingleNode("/*[local-name()='package']/*[local-name()='metadata']")
        function NodeText($name) {
            $node = $m.SelectSingleNode("*[local-name()='$name']")
            if ($node) { return $node.InnerText }
            return ''
        }
        $authors = NodeText 'authors'
        $copyright = NodeText 'copyright'
        $url = NodeText 'licenseUrl'
        $projectUrl = NodeText 'projectUrl'
        $licenseNode = $m.SelectSingleNode("*[local-name()='license']")
        if ($licenseNode) {
            $license = $licenseNode.InnerText
            $licenseType = $licenseNode.GetAttribute('type')
        }
        $repoNode = $m.SelectSingleNode("*[local-name()='repository']")
        if ($repoNode) {
            $repo = $repoNode.GetAttribute('url')
            $commit = $repoNode.GetAttribute('commit')
        }
        if ($authors) { $notes.Add("- Authors: $authors") }
        if ($copyright) { $notes.Add("- Copyright: $copyright") }
        if ($license) { $notes.Add("- Declared license ($licenseType): $license") }
        if ($url -and $url -notmatch 'deprecateLicenseUrl') { $notes.Add("- License information: $url") }
        if ($projectUrl) { $notes.Add("- Project: $projectUrl") }
        $notes.Add("- NuGet: https://www.nuget.org/packages/$packageId/$version")
        $report.Add("  License: $licenseType $license")
        $report.Add("  Repository: $repo")
        $report.Add("  Commit: $commit")
    }
    $documents = @(Get-ChildItem $folder -Recurse -File |
        Where-Object { $_.Name -match '(?i)^(license|licence|notice|third[-_. ]?party[-_. ]?notices?|copyright|copying)([._ -]|$)' })
    if ($licenseType -eq 'file' -and $license) {
        $declaredFile = Join-Path $folder $license
        if (Test-Path $declaredFile -PathType Leaf) {
            $documents += Get-Item $declaredFile
        } else { $report.Add("  REVIEW: declared license file not found: $license") }
    }
    foreach ($file in ($documents | Sort-Object FullName -Unique)) {
        $relative = $file.FullName.Substring($folder.TrimEnd('\').Length).TrimStart('\')
        $out = Join-Path $dest $relative
        New-Item -ItemType Directory -Force (Split-Path $out -Parent) | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $out -Force
        $report.Add("  Copied: $relative")
    }
    if ($documents.Count -eq 0) { $report.Add('  REVIEW: no license/notice document in package.') }
    if ($knownMpl.ContainsKey($packageId)) {
        $repo = $knownMpl[$packageId]
        $notes.Add('- License: Mozilla Public License 2.0 (MPL-2.0).')
        if ($commit -match '^[0-9a-fA-F]{40}$') {
            $notes.Add("- Corresponding source (package-declared commit): $repo/tree/$commit")
            $report.Add("  REVIEW: verify source and upstream notices: $repo/tree/$commit")
        } else {
            $notes.Add("- Upstream repository: $repo")
            $notes.Add('- Corresponding source revision: pending verification.')
            $report.Add('  REVIEW: exact MPL source revision missing; do not release yet.')
        }
    } elseif ($repo -and $commit) {
        $notes.Add("- Repository: $repo (commit $commit)")
    }
    if ($packageId -eq 'Mono.Posix.NETStandard') {
        $notes.Add('- Package-declared license document: https://go.microsoft.com/fwlink/?linkid=869050')
        $report.Add('  REVIEW: preserve full Mono license document and applicable original notices.')
    }
    $notes.Add("- Collected documents: licenses/$packageId-$version/")
    $notes.Add('')
}
$notes.Add('## PawnIO')
$notes.Add('')
$notes.Add('PawnIO is an external prerequisite downloaded separately from its official distributor when necessary. It is not bundled in the application archive.')
$notes.Add('Official project: https://pawnio.eu/')
$notes.Add('')
$notes | Set-Content (Join-Path $root 'THIRD-PARTY-NOTICES.md') -Encoding UTF8
$reportPath = Join-Path $root 'artifacts\license-review.txt'
$report | Set-Content $reportPath -Encoding UTF8
$report | Write-Output
Write-Host ''
Write-Host 'Collection complete. Review the report before releasing any binary.'

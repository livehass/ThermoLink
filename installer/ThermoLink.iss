#define MyAppName "ThermoLink"
#define MyAppVersion "0.2.0-alpha.2"
#define MyAppPublisher "ThermoLink"
#define MyAppURL "https://github.com/livehass/ThermoLink"
#define MyAppExeName "ThermoLink.Desktop.exe"

[Setup]
AppId={{9F7BBAA4-8E28-48A7-91F1-96D02DE4B77C}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/issues
AppUpdatesURL={#MyAppURL}/releases
DefaultDirName={autopf}\ThermoLink
DefaultGroupName=ThermoLink
DisableProgramGroupPage=yes
OutputDir=..\artifacts\installer
OutputBaseFilename=ThermoLink-Setup-win-x64
SetupIconFile=..\ThermoLink.Desktop\Assets\thermolink.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
LicenseFile=..\LICENSE.txt
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
MinVersion=10.0.19041
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\ThermoLink"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\ThermoLink"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[CustomMessages]
english.DotNetConsent=ThermoLink needs the .NET 10 Desktop Runtime (x64), version 10.0.15 or a later 10.0 patch. Download and open the official Microsoft installer now?
brazilianportuguese.DotNetConsent=O ThermoLink precisa do .NET 10 Desktop Runtime (x64), versão 10.0.15 ou atualização posterior da série 10.0. Deseja baixar e abrir o instalador oficial da Microsoft agora?
english.PawnIOConsent=ThermoLink requires PawnIO 2.2.0 or newer. Download and install the official signed edition now?
brazilianportuguese.PawnIOConsent=O ThermoLink precisa do PawnIO 2.2.0 ou superior. Deseja baixar e instalar a edição oficial assinada agora?
english.PrerequisiteRequired=The required dependency is not installed:
brazilianportuguese.PrerequisiteRequired=A dependência necessária não está instalada:
english.DownloadFailed=Dependency download or integrity check failed:
brazilianportuguese.DownloadFailed=Falha no download ou na verificação de integridade da dependência:
english.InstallFailed=Dependency installation failed or was cancelled:
brazilianportuguese.InstallFailed=A instalação da dependência falhou ou foi cancelada:
english.RestartRequired=Restart Windows and run ThermoLink Setup again.
brazilianportuguese.RestartRequired=Reinicie o Windows e execute o instalador do ThermoLink novamente.
english.NotDetected=The required dependency was not detected after installation:
brazilianportuguese.NotDetected=A dependência necessária não foi detectada após a instalação:

[Code]
const
  DotNetMinimumPatch = 15;
  DotNetRegistryKey = 'SOFTWARE\dotnet\Setup\InstalledVersions\x64';
  DotNetUrl = 'https://download.microsoft.com/download/b477fae7-19d5-41a2-ba11-105d9bab54f8/276d0de6-d558-4859-a3fe-65103e17a1ec/windowsdesktop-runtime-10.0.15-win-x64.exe';
  DotNetSHA256 = 'E61B030C1673EDFA3C0844502EFF83198C46AF9E7DF70DFC6E2EFC5B11EA513A';
  PawnIORegistryKey = 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO';
  PawnIOServiceKey = 'SYSTEM\CurrentControlSet\Services\PawnIO';
  PawnIOUrl = 'https://github.com/namazso/PawnIO.Setup/releases/download/2.2.0/PawnIO_setup.exe';
  PawnIOSHA256 = '1f519a22e47187f70a1379a48ca604981c4fcf694f4e65b734aaa74a9fba3032';

// Require an installed stable 10.0 patch, not a preview or another major version.
function IsSupportedDotNetVersion(Version: String): Boolean;
var
  PatchText: String;
  Patch: Integer;
begin
  Result := False;
  if Pos('10.0.', Version) <> 1 then Exit;
  PatchText := Copy(Version, 6, Length(Version));
  Patch := StrToIntDef(PatchText, -1);
  Result := (Patch >= DotNetMinimumPatch) and (IntToStr(Patch) = PatchText);
end;

function HasSharedFramework(Root, Framework, RequiredDll: String): Boolean;
var
  FindRec: TFindRec;
  FrameworkPath: String;
begin
  Result := False;
  FrameworkPath := AddBackslash(Root) + 'shared\' + Framework + '\';
  if FindFirst(FrameworkPath + '10.0.*', FindRec) then
  begin
    try
      repeat
        if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
          if IsSupportedDotNetVersion(FindRec.Name) then
            if FileExists(FrameworkPath + FindRec.Name + '\' + RequiredDll) then
            begin
              Result := True;
              Exit;
            end;
      until not FindNext(FindRec);
    finally
      FindClose(FindRec);
    end;
  end;
end;

function HasDotNetAtRoot(Root: String): Boolean;
begin
  Result := False;
  if Root = '' then Exit;
  if not FileExists(AddBackslash(Root) + 'dotnet.exe') then Exit;
  Result := HasSharedFramework(Root, 'Microsoft.NETCore.App', 'System.Private.CoreLib.dll') and
    HasSharedFramework(Root, 'Microsoft.WindowsDesktop.App', 'PresentationFramework.dll');
end;

function IsDotNetInstalled: Boolean;
var
  Root: String;
begin
  // The official x64 installer registers its machine-wide install location.
  Result := False;
  if RegQueryStringValue(HKLM32, DotNetRegistryKey, 'InstallLocation', Root) then
    if HasDotNetAtRoot(Root) then
    begin
      Result := True;
      Exit;
    end;
  if RegQueryStringValue(HKLM64, DotNetRegistryKey, 'InstallLocation', Root) then
    if HasDotNetAtRoot(Root) then
    begin
      Result := True;
      Exit;
    end;
  Result := HasDotNetAtRoot(ExpandConstant('{pf64}\dotnet'));
end;

function IsPawnIOInstalled: Boolean;
var
  InstalledVersion: String;
  InstalledPacked, MinimumPacked: Int64;
begin
  Result := False;
  if not RegQueryStringValue(HKLM64, PawnIORegistryKey, 'DisplayVersion', InstalledVersion) then Exit;
  if not StrToVersion(InstalledVersion, InstalledPacked) then Exit;
  if not StrToVersion('2.2.0', MinimumPacked) then Exit;
  Result := (ComparePackedVersion(InstalledPacked, MinimumPacked) >= 0) and
    RegKeyExists(HKLM64, PawnIOServiceKey);
end;

// Keep the vendor UI visible so the user can review its own terms and consent.
// Silent ThermoLink installs require the dependencies to be preinstalled.
function InstallPrerequisite(Name, ConsentMessage, Url, Hash, FileName,
  Arguments: String; var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  Result := '';
  if WizardSilent then
  begin
    Result := CustomMessage('PrerequisiteRequired') + ' ' + Name;
    Exit;
  end;
  if MsgBox(CustomMessage(ConsentMessage), mbConfirmation, MB_YESNO) <> IDYES then
  begin
    Result := CustomMessage('PrerequisiteRequired') + ' ' + Name;
    Exit;
  end;
  Log('Downloading prerequisite: ' + Name);
  try
    DownloadTemporaryFile(Url, FileName, Hash, nil);
  except
    Result := CustomMessage('DownloadFailed') + ' ' + Name + '. ' + GetExceptionMessage;
    Exit;
  end;
  Log('Running prerequisite installer: ' + Name);
  if not Exec(ExpandConstant('{tmp}\') + FileName, Arguments, '', SW_SHOWNORMAL,
    ewWaitUntilTerminated, ResultCode) then
  begin
    Result := CustomMessage('InstallFailed') + ' ' + Name + '. ' + SysErrorMessage(ResultCode);
    Exit;
  end;
  Log(Name + ' installer exit code: ' + IntToStr(ResultCode));
  if (ResultCode = 3010) or (ResultCode = 1641) then
  begin
    NeedsRestart := True;
    Result := CustomMessage('RestartRequired');
    Exit;
  end;
  if ResultCode <> 0 then
    Result := CustomMessage('InstallFailed') + ' ' + Name + ' (' + IntToStr(ResultCode) + ').';
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if not IsDotNetInstalled then
  begin
    Result := InstallPrerequisite('.NET 10 Desktop Runtime x64', 'DotNetConsent',
      DotNetUrl, DotNetSHA256, 'windowsdesktop-runtime-10.0.15-win-x64.exe',
      '/install /norestart', NeedsRestart);
    if Result <> '' then Exit;
    if not IsDotNetInstalled then
    begin
      Result := CustomMessage('NotDetected') + ' .NET 10 Desktop Runtime x64';
      Exit;
    end;
  end;
  Log('Compatible .NET Desktop Runtime detected.');

  if not IsPawnIOInstalled then
  begin
    Result := InstallPrerequisite('PawnIO', 'PawnIOConsent', PawnIOUrl, PawnIOSHA256,
      'PawnIO_setup.exe', '', NeedsRestart);
    if Result <> '' then Exit;
    if not IsPawnIOInstalled then
    begin
      Result := CustomMessage('NotDetected') + ' PawnIO';
      Exit;
    end;
  end;
  Log('Compatible PawnIO installation detected.');
end;

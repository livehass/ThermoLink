
#define MyAppName "ThermoLink"
#define MyAppVersion "0.2.0-alpha.1"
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
Source: "..\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\ThermoLink"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\ThermoLink"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[CustomMessages]
english.PawnIOConsent=ThermoLink requires PawnIO 2.2.0 or newer. Download and install the official signed edition now?
brazilianportuguese.PawnIOConsent=O ThermoLink precisa do PawnIO 2.2.0 ou superior. Deseja baixar e instalar a edição oficial assinada agora?

[Code]
const
  PawnIORegistryKey =
    'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO';

  PawnIOServiceKey =
    'SYSTEM\CurrentControlSet\Services\PawnIO';

  PawnIOUrl =
    'https://github.com/namazso/PawnIO.Setup/releases/download/2.2.0/PawnIO_setup.exe';

  PawnIOSHA256 =
    '1f519a22e47187f70a1379a48ca604981c4fcf694f4e65b734aaa74a9fba3032';

function IsPawnIOInstalled: Boolean;
var
  InstalledVersion: String;
  InstalledPacked: Int64;
  MinimumPacked: Int64;
begin
  Result := False;

  if not RegQueryStringValue(
    HKLM64,
    PawnIORegistryKey,
    'DisplayVersion',
    InstalledVersion
  ) then
    Exit;

  if not StrToVersion(
    InstalledVersion,
    InstalledPacked
  ) then
    Exit;

  if not StrToVersion(
    '2.2.0',
    MinimumPacked
  ) then
    Exit;

  Result :=
    (ComparePackedVersion(
      InstalledPacked,
      MinimumPacked
    ) >= 0) and
    RegKeyExists(HKLM64, PawnIOServiceKey);
end;

function PrepareToInstall(
  var NeedsRestart: Boolean
): String;
var
  InstallerPath: String;
  ResultCode: Integer;
begin
  Result := '';

  if IsPawnIOInstalled then
  begin
    Log('Compatible PawnIO installation detected.');
    Exit;
  end;

  if WizardSilent then
  begin
    Result :=
      'Install PawnIO 2.2.0 or newer before silent setup.';
    Exit;
  end;

  if MsgBox(
    ExpandConstant('{cm:PawnIOConsent}'),
    mbConfirmation,
    MB_YESNO
  ) <> IDYES then
  begin
    Result := 'PawnIO installation is required.';
    Exit;
  end;

  try
    DownloadTemporaryFile(
      PawnIOUrl,
      'PawnIO_setup.exe',
      PawnIOSHA256,
      nil
    );
  except
    Result :=
      'PawnIO download failed: ' +
      GetExceptionMessage;
    Exit;
  end;

  InstallerPath :=
    ExpandConstant('{tmp}\PawnIO_setup.exe');

  if not Exec(
    InstallerPath,
    '',
    '',
    SW_SHOWNORMAL,
    ewWaitUntilTerminated,
    ResultCode
  ) then
  begin
    Result := 'Could not start the PawnIO installer.';
    Exit;
  end;

  if ResultCode = 3010 then
  begin
    NeedsRestart := True;
    Result :=
      'Restart Windows and run ThermoLink Setup again.';
    Exit;
  end;

  if ResultCode <> 0 then
  begin
    Result :=
      'PawnIO setup failed. Exit code: ' +
      IntToStr(ResultCode);
    Exit;
  end;

  if not IsPawnIOInstalled then
  begin
    Result :=
      'A compatible PawnIO installation was not detected.';
    Exit;
  end;

  Log('PawnIO installation completed successfully.');
end;

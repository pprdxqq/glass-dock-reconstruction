#define AppName "Glass Dock"
#define AppVersion "0.1.0"
#define AppPublisher "PRDXQ"

[Setup]
AppId={{6E9C0B9D-39B2-4F0E-94BA-3D8D24F20B01}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\GlassDock
DefaultGroupName={#AppName}
PrivilegesRequired=lowest
OutputDir=..\artifacts\installer
OutputBaseFilename=GlassDock-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\GlassDock.exe
ArchitecturesInstallIn64BitMode=x64

[Files]
Source: "..\artifacts\GlassDock\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\GlassDock.exe"
Name: "{userdesktop}\{#AppName}"; Filename: "{app}\GlassDock.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Run]
Filename: "{app}\GlassDock.exe"; Description: "Launch Glass Dock"; Flags: nowait postinstall skipifsilent

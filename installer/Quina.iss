; Instalador por usuário: não pede administrador.
#define Versao "0.0.1"

[Setup]
AppId={{6C1D7E2A-5B8F-4C1E-9A3D-2F7B8E4A1C90}
AppName=Quina
AppVersion={#Versao}
AppPublisher=Rafael
DefaultDirName={localappdata}\Programs\Quina
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\out
OutputBaseFilename=Quina-Instalador-{#Versao}
Compression=lzma2/ultra64
SolidCompression=yes
UninstallDisplayIcon={app}\Quina.exe
CloseApplications=yes

[Languages]
Name: "ptbr"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\Quina"; Filename: "{app}\Quina.exe"

[Run]
Filename: "{app}\Quina.exe"; Description: "Abrir o Quina agora"; Flags: nowait postinstall

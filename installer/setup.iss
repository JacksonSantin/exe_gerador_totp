; Script do instalador (Inno Setup) para o TOTP Authenticator.
; Gera um instalador com desinstalador registrado no Windows
; (aparece em "Aplicativos" / "Adicionar ou remover programas").

#define MyAppName "TOTP Authenticator"
#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#define MyAppPublisher "TOTP Authenticator"
#define MyAppExeName "TotpAuthenticator.exe"

[Setup]
; AppId identifica o programa de forma única (não mude depois de publicar).
AppId={{B6E3F2A1-4C7D-4E59-9A1B-9C2D3E4F5A6B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\TOTP Authenticator
DefaultGroupName=TOTP Authenticator
UninstallDisplayIcon={app}\{#MyAppExeName}
OutputDir=..\dist
OutputBaseFilename=TotpAuthenticator-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
; Permite instalar sem privilégios de administrador (por usuário),
; mas oferece a opção de instalar para todos os usuários.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\publish\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\TOTP Authenticator"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Desinstalar TOTP Authenticator"; Filename: "{uninstallexe}"
Name: "{autodesktop}\TOTP Authenticator"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,TOTP Authenticator}"; Flags: nowait postinstall skipifsilent

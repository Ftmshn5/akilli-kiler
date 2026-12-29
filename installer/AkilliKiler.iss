; Akıllı Kiler kurulum betiği (Inno Setup 6)
; Derleme: ISCC.exe installer\AkilliKiler.iss   (önce: dotnet publish src/AkilliKiler.UI -c Release -r win-x64 --self-contained true -o publish)

#define UygulamaAdi "Akıllı Kiler"
#define Surum "1.0"

[Setup]
AppId={{7B2E5C1A-3D4F-4E8A-9A61-5C0D2F8B7E13}
AppName={#UygulamaAdi}
AppVersion={#Surum}
DefaultGroupName={#UygulamaAdi}
UninstallDisplayIcon={app}\AkilliKiler.UI.exe
OutputDir=..
OutputBaseFilename=AkilliKiler_Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Kullanıcı klasörüne kurulur: ayar dosyası yönetici izni olmadan düzenlenebilir.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
DefaultDirName={userpf}\Akilli Kiler
InfoBeforeFile=docker-ollama-gerekli.txt
WizardStyle=modern

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Ek kısayollar:"

[Files]
; appsettings.Local.json gizli bilgi içerir (veritabanı parolası); kuruluma ASLA girmez.
Source: "..\publish\*"; DestDir: "{app}"; Excludes: "appsettings.Local.json,*.pdb"; Flags: recursesubdirs ignoreversion
Source: "..\src\AkilliKiler.UI\appsettings.example.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\docker-compose.yml"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\.env.example"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\AkilliKiler.UI.exe"; WorkingDir: "{app}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{userdesktop}\{#UygulamaAdi}"; Filename: "{app}\AkilliKiler.UI.exe"; WorkingDir: "{app}"; Tasks: masaustu

[Run]
Filename: "{app}\AkilliKiler.UI.exe"; Description: "{#UygulamaAdi} uygulamasını başlat"; Flags: nowait postinstall skipifsilent unchecked

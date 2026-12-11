; =====================================================================
;  Script Inno Setup : fabrique le programme d'installation Setup_SAV.exe
;
;  Ne pas lancer ce fichier directement : utiliser creer-installeur.ps1,
;  qui compile d'abord l'application puis exécute ce script.
; =====================================================================

#define NomApplication "Application SAV"
#define Version        "1.1.0"
#define Editeur        "BTS SIO SLAM - Projet SAV"
#define NomExe         "SAV.exe"

[Setup]
; Identifiant unique de l'application (ne jamais le changer : il sert aux mises à jour
; et à la désinstallation).
AppId={{BD9D99CC-3D4B-4B6F-AB63-C04D62F79E80}
AppName={#NomApplication}
AppVersion={#Version}
AppPublisher={#Editeur}
DefaultDirName={autopf}\SAV
DefaultGroupName={#NomApplication}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#NomExe}
UninstallDisplayName={#NomApplication}

; Installation possible sans droits administrateur (pratique sur un PC du lycée).
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog

; L'application est compilée pour Windows 64 bits.
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; Fichier produit : Installeur\Sortie\Setup_SAV.exe
OutputDir=Sortie
OutputBaseFilename=Setup_SAV
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "bureau"; Description: "Créer un raccourci sur le Bureau"; GroupDescription: "Raccourcis :"

[Files]
; Tout le contenu du dossier "publication" (l'application + .NET inclus).
Source: "publication\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#NomApplication}"; Filename: "{app}\{#NomExe}"
Name: "{autodesktop}\{#NomApplication}"; Filename: "{app}\{#NomExe}"; Tasks: bureau

[Run]
Filename: "{app}\{#NomExe}"; Description: "Lancer {#NomApplication}"; Flags: nowait postinstall skipifsilent

; Remarque : la base de données (AppData\Local\SAV\sav.db) n'est pas supprimée à la
; désinstallation, pour ne pas perdre les tickets si l'on réinstalle l'application.

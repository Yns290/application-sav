# =====================================================================
#  Fabrique le programme d'installation Setup_SAV.exe en 2 étapes :
#    1. "dotnet publish" : compile l'application en version finale, avec .NET inclus
#       (l'ordinateur qui l'installe n'aura rien d'autre à installer) ;
#    2. Inno Setup : emballe le tout dans un seul fichier Setup_SAV.exe.
#
#  Utilisation (dans PowerShell, depuis le dossier du projet) :
#     .\Installeur\creer-installeur.ps1
#  Résultat : Installeur\Sortie\Setup_SAV.exe
# =====================================================================

$ErrorActionPreference = "Stop"
$dossierInstalleur = $PSScriptRoot
$dossierProjet = Split-Path $dossierInstalleur -Parent
$dossierPublication = Join-Path $dossierInstalleur "publication"

Write-Host "1/2 - Compilation de l'application..." -ForegroundColor Cyan
if (Test-Path $dossierPublication) { Remove-Item $dossierPublication -Recurse -Force }
dotnet publish (Join-Path $dossierProjet "SAV.WinForms\SAV.WinForms.csproj") `
    -c Release -r win-x64 --self-contained true -o $dossierPublication -nologo
if ($LASTEXITCODE -ne 0) { throw "La compilation a échoué." }

Write-Host "2/2 - Création du programme d'installation..." -ForegroundColor Cyan
$iscc = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw "Inno Setup 6 est introuvable. Installez-le avec : winget install JRSoftware.InnoSetup" }

& $iscc /Q (Join-Path $dossierInstalleur "SAV.iss")
if ($LASTEXITCODE -ne 0) { throw "Inno Setup a échoué." }

$setup = Join-Path $dossierInstalleur "Sortie\Setup_SAV.exe"
$tailleMo = [math]::Round((Get-Item $setup).Length / 1MB, 1)
Write-Host "Terminé : $setup ($tailleMo Mo)" -ForegroundColor Green

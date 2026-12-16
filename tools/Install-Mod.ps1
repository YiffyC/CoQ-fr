[CmdletBinding()]
param(
  [string]$ProjectRoot = '',
  [string]$ModsRoot = (Join-Path $env:USERPROFILE 'AppData\LocalLow\Freehold Games\CavesOfQud\Mods'),
  [string]$ModFolderName = 'CoQ-fr'
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
  $ProjectRoot = Split-Path -Parent $PSScriptRoot
}

& (Join-Path $PSScriptRoot 'Validate-Mod.ps1') -ProjectRoot $ProjectRoot

$modsPath = [IO.Path]::GetFullPath($ModsRoot).TrimEnd([IO.Path]::DirectorySeparatorChar)
$targetPath = [IO.Path]::GetFullPath((Join-Path $modsPath $ModFolderName))
$expectedPrefix = $modsPath + [IO.Path]::DirectorySeparatorChar
if (-not $targetPath.StartsWith($expectedPrefix, [StringComparison]::OrdinalIgnoreCase)) {
  throw "Dossier cible refusé : $targetPath"
}

$targetLanguages = Join-Path $targetPath 'languages'
New-Item -ItemType Directory -Path $targetLanguages -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $ProjectRoot 'manifest.json') -Destination $targetPath -Force
Copy-Item -Path (Join-Path $ProjectRoot 'languages\*') -Destination $targetLanguages -Recurse -Force

Write-Host "Mod installé dans : $targetPath" -ForegroundColor Green
Write-Host 'Relance Caves of Qud, active le mod, puis choisis Français dans Languages.'

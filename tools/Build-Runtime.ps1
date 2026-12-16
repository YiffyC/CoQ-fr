[CmdletBinding()]
param(
  [string]$ProjectRoot = '',
  [string]$Csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe',
  [string]$GameManagedPath = 'O:\SteamLibrary\steamapps\common\Caves of Qud\CoQ_Data\Managed'
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
  $ProjectRoot = Split-Path -Parent $PSScriptRoot
}

$buildRoot = Join-Path $ProjectRoot '.translation-cache\runtime-build'
$source = Join-Path $ProjectRoot 'languages\lang-fr\CODE\FrenchRuntimePostprocessor.cs'
$built = Join-Path $buildRoot 'COQFR.dll'
$destination = Join-Path $ProjectRoot 'languages\lang-fr\COQFR\COQFR.dll'

if (-not (Test-Path -LiteralPath $Csc -PathType Leaf)) {
  throw "Compilateur C# introuvable : $Csc"
}
New-Item -ItemType Directory -Path $buildRoot -Force | Out-Null
$arguments = @(
  '/nologo',
  '/target:library',
  '/optimize+',
  '/define:COQFR_PREBUILT',
  "/out:$built",
  $source,
  "/reference:$(Join-Path $GameManagedPath 'Assembly-CSharp.dll')",
  "/reference:$(Join-Path $GameManagedPath '0Harmony.dll')",
  "/reference:$(Join-Path $GameManagedPath 'Newtonsoft.Json.dll')",
  "/reference:$(Join-Path $GameManagedPath 'UnityEngine.CoreModule.dll')",
  "/reference:$(Join-Path $GameManagedPath 'netstandard.dll')"
)
& $Csc @arguments
if ($LASTEXITCODE -ne 0) {
  throw 'Échec de la compilation de COQFR.dll.'
}

if (-not (Test-Path -LiteralPath $built -PathType Leaf)) {
  throw "DLL compilée introuvable : $built"
}
Copy-Item -LiteralPath $built -Destination $destination -Force
Write-Host "Composant dynamique compilé : $destination" -ForegroundColor Green

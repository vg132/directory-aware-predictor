# Builds Release output and copies a installable module folder (DLL + manifest only).
param(
    [string]$Version = '0.1.0',
    [string]$OutRoot = "$PSScriptRoot\..\dist"
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '..\DirectoryAwarePredictor.csproj'
$moduleName = 'DirectoryAwarePredictor'

dotnet publish $project -c Release -o (Join-Path $OutRoot '_build') | Out-Null

$dest = Join-Path $OutRoot "$moduleName\$Version"
New-Item -ItemType Directory -Force -Path $dest | Out-Null

Copy-Item (Join-Path $OutRoot '_build\DirectoryAwarePredictor.dll') $dest -Force
Copy-Item (Join-Path $OutRoot '_build\DirectoryAwarePredictor.psd1') $dest -Force

# Zip for copying to other machines
$zip = Join-Path $OutRoot "$moduleName-$Version.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $OutRoot $moduleName) -DestinationPath $zip

Write-Host "Module folder: $dest"
Write-Host "Zip archive:   $zip"
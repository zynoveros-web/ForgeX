[CmdletBinding()]
param([string]$InstallDirectory = "$env:LOCALAPPDATA\Programs\ForgeX")
$ErrorActionPreference = "Stop"
$answer = Read-Host "Remove ForgeX from this Windows user? Type YES to continue"
if ($answer -cne "YES") { Write-Host "Uninstall cancelled."; exit 0 }
$path = [Environment]::GetEnvironmentVariable("Path", "User")
$entries = @($path -split ";" | Where-Object { $_ -and $_ -ne $InstallDirectory })
[Environment]::SetEnvironmentVariable("Path", ($entries -join ";"), "User")
Remove-Item "HKCU:\Software\Classes\.fgx" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item "HKCU:\Software\Classes\ForgeX.SourceFile" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\ForgeX" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\ForgeX") -Recurse -Force -ErrorAction SilentlyContinue
if (Test-Path $InstallDirectory) { Remove-Item $InstallDirectory -Recurse -Force }
Write-Host "ForgeX has been removed. Open a new terminal to refresh PATH." -ForegroundColor Green
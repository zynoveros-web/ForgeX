[CmdletBinding()]
param(
  [string]$InstallDirectory = "$env:LOCALAPPDATA\Programs\ForgeX",
  [switch]$LaunchStudio
)
$ErrorActionPreference = "Stop"
$repo = "zynoveros-web/ForgeX"
$temp = Join-Path $env:TEMP ("ForgeX-" + [guid]::NewGuid().ToString("N"))
try {
  Write-Host "ForgeX for Windows" -ForegroundColor Cyan
  Write-Host "Finding the latest published Windows package..."
  $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/releases/latest" -Headers @{"User-Agent"="ForgeX-Installer"}
  $asset = $release.assets | Where-Object { $_.name -eq "ForgeX-win-x64.zip" } | Select-Object -First 1
  if (-not $asset) { throw "The latest release does not contain ForgeX-win-x64.zip. No installation was made." }

  New-Item -ItemType Directory -Path $temp -Force | Out-Null
  $zip = Join-Path $temp $asset.name
  Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $zip
  if ((Get-Item $zip).Length -lt 1MB) { throw "The downloaded package is unexpectedly small. Installation cancelled." }

  $stage = Join-Path $temp "package"
  Expand-Archive -Path $zip -DestinationPath $stage -Force
  $cli = Join-Path $stage "fgx.exe"
  $studio = Join-Path $stage "ForgeX.Studio.exe"
  if (-not (Test-Path $cli) -or -not (Test-Path $studio)) {
    throw "Package validation failed: fgx.exe and ForgeX.Studio.exe are both required."
  }

  if (Test-Path $InstallDirectory) {
    $backup = Join-Path $temp "previous"
    Move-Item -Path $InstallDirectory -Destination $backup
  }
  New-Item -ItemType Directory -Path $InstallDirectory -Force | Out-Null
  Copy-Item -Path (Join-Path $stage "*") -Destination $InstallDirectory -Recurse -Force

  $userPath = [Environment]::GetEnvironmentVariable("Path", "User")
  $entries = @($userPath -split ";" | Where-Object { $_ })
  if ($entries -notcontains $InstallDirectory) {
    [Environment]::SetEnvironmentVariable("Path", (($entries + $InstallDirectory) -join ";"), "User")
  }

  $progId = "ForgeX.SourceFile"
  New-Item "HKCU:\Software\Classes\.fgx" -Force | Out-Null
  Set-Item "HKCU:\Software\Classes\.fgx" $progId
  New-Item "HKCU:\Software\Classes\$progId\DefaultIcon" -Force | Out-Null
  Set-Item "HKCU:\Software\Classes\$progId\DefaultIcon" ('"' + $studio + '",0')
  New-Item "HKCU:\Software\Classes\$progId\shell\open\command" -Force | Out-Null
  Set-Item "HKCU:\Software\Classes\$progId" "ForgeX source file"
  Set-Item "HKCU:\Software\Classes\$progId\shell\open\command" ('"' + $studio + '" "%1"')

  $startMenu = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\ForgeX"
  New-Item -ItemType Directory -Path $startMenu -Force | Out-Null
  $shell = New-Object -ComObject WScript.Shell
  $shortcut = $shell.CreateShortcut((Join-Path $startMenu "ForgeX Studio.lnk"))
  $shortcut.TargetPath = $studio
  $shortcut.WorkingDirectory = $InstallDirectory
  $shortcut.Save()

  Write-Host ""
  Write-Host "ForgeX installed successfully." -ForegroundColor Green
  Write-Host "Desktop IDE: $studio"
  Write-Host "Command: open a NEW CMD window and type fgx"
  Write-Host "File support: double-click .fgx files to open ForgeX Studio"
  if ($LaunchStudio) { Start-Process $studio }
}
catch {
  Write-Error $_
  exit 1
}
finally {
  if (Test-Path $temp) { Remove-Item $temp -Recurse -Force -ErrorAction SilentlyContinue }
}
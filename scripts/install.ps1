[CmdletBinding()]
param([string]$InstallDirectory="$env:LOCALAPPDATA\Programs\ForgeX")
$ErrorActionPreference="Stop"
$repo="zynoveros-web/ForgeX"
Write-Host "ForgeX Installer" -ForegroundColor Cyan
try {
  $release=Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/releases/latest" -Headers @{"User-Agent"="ForgeX-Installer"}
  $asset=$release.assets|Where-Object{$_.name -match "win-x64.*\.zip$"}|Select-Object -First 1
  if(-not $asset){throw "No Windows x64 release package is published yet. The installer is ready for the first packaged release."}
  $temp=Join-Path $env:TEMP ("ForgeX-"+[guid]::NewGuid().ToString("N"));New-Item -ItemType Directory $temp|Out-Null
  $zip=Join-Path $temp $asset.name;Invoke-WebRequest $asset.browser_download_url -OutFile $zip
  New-Item -ItemType Directory $InstallDirectory -Force|Out-Null
  Expand-Archive $zip $InstallDirectory -Force
  $exe=Join-Path $InstallDirectory "fgx.exe";if(-not(Test-Path $exe)){throw "Package did not contain fgx.exe."}
  $entries=@([Environment]::GetEnvironmentVariable("Path","User") -split ";"|Where-Object{$_})
  if($entries -notcontains $InstallDirectory){[Environment]::SetEnvironmentVariable("Path",(($entries+$InstallDirectory)-join ";"),"User")}
  $id="ForgeX.SourceFile"
  New-Item "HKCU:\Software\Classes\.fgx" -Force|Out-Null
  Set-Item "HKCU:\Software\Classes\.fgx" $id
  New-Item "HKCU:\Software\Classes\$id\shell\open\command" -Force|Out-Null
  Set-Item "HKCU:\Software\Classes\$id" "ForgeX source file"
  Set-Item "HKCU:\Software\Classes\$id\shell\open\command" ('"'+$exe+'" run "%1"')
  Write-Host "ForgeX CLI installed at $InstallDirectory" -ForegroundColor Green
  Write-Host "Open a new CMD window and run: fgx help"
  Write-Warning "This preview installs the CLI only. ForgeX Studio will ship in a later milestone."
  Remove-Item $temp -Recurse -Force
}catch{Write-Error $_;exit 1}

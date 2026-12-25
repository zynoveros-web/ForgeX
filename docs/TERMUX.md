# ForgeX on Android with Termux

The experimental Android route is **Termux + Ubuntu through PRoot**. This is a Linux userland development environment, not a native Android app. It runs the ForgeX CLI/interpreter, not Windows Studio.

## Requirements

- Android ARM64 device (aarch64)
- Termux from a trusted source
- Internet connection and sufficient free storage
- Ubuntu PRoot and the .NET 11 SDK

## Install

Run in Termux:

~~~bash
pkg update && pkg upgrade -y
pkg install git proot-distro -y
git clone https://github.com/zynoveros-web/ForgeX.git
cd ForgeX
bash scripts/install-termux.sh
~~~

The script prepares Ubuntu PRoot, installs Git and the .NET 11 SDK, clones/updates ForgeX inside Ubuntu, builds the CLI, and runs smoke tests.

## Run ForgeX

~~~bash
proot-distro login ubuntu
cd /root/ForgeX
dotnet run --project src/ForgeX.Cli -- version
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
dotnet run --project src/ForgeX.Cli -- check examples/hello/main.fgx
~~~

Create a project:

~~~bash
dotnet run --project src/ForgeX.Cli -- new HelloAndroid
cd HelloAndroid
dotnet run --project /root/ForgeX/src/ForgeX.Cli -- run main.fgx
~~~

## Limitations

- CLI/interpreter only; Windows Forms Studio is unavailable.
- PRoot is not a full virtual machine or Android-native runtime.
- Native Android APK/AAB generation is not implemented.
- The current language is an early preview; see [implementation status](IMPLEMENTATION.md).
- If the .NET 11 package is unavailable for the Ubuntu image or architecture, the installer stops rather than silently selecting another SDK.

## Troubleshooting

Check architecture:

~~~bash
uname -m
~~~

Expected: aarch64 or arm64.

Check Ubuntu and .NET:

~~~bash
proot-distro list
dotnet --info
dotnet --list-sdks
~~~

Rebuild from /root/ForgeX:

~~~bash
dotnet clean
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project tests/ForgeX.SmokeTests/ForgeX.SmokeTests.csproj -c Release
~~~

When reporting a Termux issue, include Android version, architecture, Termux version/source, Ubuntu distribution, dotnet --info, and the full error. Remove personal paths and secrets from public logs.

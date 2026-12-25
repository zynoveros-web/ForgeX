#!/data/data/com.termux/files/usr/bin/bash
set -Eeuo pipefail

if [[ -z "\${PREFIX:-}" || ! -d "$PREFIX" ]]; then
  echo "Run this script inside Termux, not inside Ubuntu or a regular Linux shell."
  exit 1
fi

case "$(uname -m)" in
  aarch64|arm64) ;;
  *)
    echo "This experimental installer currently targets Android ARM64 (aarch64)."
    echo "Detected: $(uname -m)"
    exit 2
    ;;
esac

echo "[1/4] Installing Termux prerequisites..."
pkg update -y
pkg install -y git proot-distro

echo "[2/4] Preparing Ubuntu PRoot..."
if ! proot-distro login ubuntu -- true >/dev/null 2>&1; then
  proot-distro install ubuntu
fi

echo "[3/4] Installing .NET 11 and preparing ForgeX inside Ubuntu..."
proot-distro login ubuntu -- bash -lc '
set -Eeuo pipefail
export DEBIAN_FRONTEND=noninteractive
apt-get update
apt-get install -y ca-certificates curl git software-properties-common

if ! command -v dotnet >/dev/null 2>&1 || ! dotnet --list-sdks | grep -q "^11\\."; then
  add-apt-repository -y ppa:dotnet/backports
  apt-get update
  apt-get install -y dotnet-sdk-11.0
fi

if [[ ! -d /root/ForgeX/.git ]]; then
  git clone https://github.com/zynoveros-web/ForgeX.git /root/ForgeX
else
  git -C /root/ForgeX pull --ff-only
fi

cd /root/ForgeX
dotnet --info
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project tests/ForgeX.SmokeTests/ForgeX.SmokeTests.csproj -c Release
'

echo "[4/4] Done."
echo "Enter Ubuntu with: proot-distro login ubuntu"
echo "Then run:"
echo "  cd /root/ForgeX"
echo "  dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx"

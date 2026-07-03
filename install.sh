#!/usr/bin/env bash
set -euo pipefail

echo "=========================================="
echo "      JJ RepoPack (jjx) Installer         "
echo "=========================================="

OS="$(uname -s | tr '[:upper:]' '[:lower:]')"
ARCH="$(uname -m)"

case "$OS" in
    linux*)  OS_TYPE="linux" ;;
    darwin*) OS_TYPE="osx" ;;
    *)       echo "Error: Unsupported operating system ($OS)." && exit 1 ;;
esac

case "$ARCH" in
    x86_64|amd64) ARCH_TYPE="x64" ;;
    arm64|aarch64) ARCH_TYPE="arm64" ;;
    *)             echo "Error: Unsupported architecture ($ARCH)." && exit 1 ;;
esac

RID="${OS_TYPE}-${ARCH_TYPE}"
echo "[*] Detected platform: $RID"

INSTALL_DIR="${INSTALL_DIR:-$HOME/.local/bin}"
mkdir -p "$INSTALL_DIR"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
LOCAL_DIST="$SCRIPT_DIR/dist/$RID/jjx"

DOTNET_CMD=""
if command -v dotnet &> /dev/null; then
    DOTNET_CMD="dotnet"
elif [ -f "$HOME/.dotnet/dotnet" ]; then
    DOTNET_CMD="$HOME/.dotnet/dotnet"
fi

if [ -f "$LOCAL_DIST" ]; then
    echo "[*] Installing pre-built local binary from dist/$RID..."
    cp "$LOCAL_DIST" "$INSTALL_DIR/jjx"
    chmod +x "$INSTALL_DIR/jjx"
elif [ -n "$DOTNET_CMD" ] && [ -f "$SCRIPT_DIR/src/JJ.RepoPack.sln" ]; then
    echo "[*] Building single-file release binary from local source..."
    "$DOTNET_CMD" publish "$SCRIPT_DIR/src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj" \
        -c Release \
        -r "$RID" \
        --self-contained true \
        -p:PublishSingleFile=true \
        -p:IncludeNativeLibrariesForSelfExtract=true \
        -o "$SCRIPT_DIR/dist/$RID" \
        --verbosity quiet
    cp "$SCRIPT_DIR/dist/$RID/jjx" "$INSTALL_DIR/jjx"
    chmod +x "$INSTALL_DIR/jjx"
else
    echo "Error: Could not find pre-built binary at dist/$RID/jjx and dotnet CLI is not available to build from source."
    echo "Please install .NET 8.0 SDK or run build_release.sh first."
    exit 1
fi

echo "[+] Successfully installed jjx to $INSTALL_DIR/jjx"
echo ""
if [[ ":$PATH:" != *":$INSTALL_DIR:"* ]]; then
    echo "Notice: $INSTALL_DIR is not currently in your PATH."
    echo "Add the following line to your ~/.bashrc or ~/.zshrc:"
    echo "    export PATH=\"\$HOME/.local/bin:\$PATH\""
    echo ""
fi

echo "Run 'jjx --help' to get started!"
echo "=========================================="

#!/usr/bin/env bash
set -e

echo "🚀 Building JJ RepoPack (Windows Standalone Single-File .exe cross-compiled from Linux)..."

OUT_DIR="./releases/windows"
mkdir -p "$OUT_DIR"

# Resolve dotnet command
DOTNET_CMD="dotnet"
if ! command -v dotnet &> /dev/null; then
    if [ -x "$HOME/.dotnet/dotnet" ]; then
        DOTNET_CMD="$HOME/.dotnet/dotnet"
    else
        echo "❌ Error: 'dotnet' CLI not found in PATH or ~/.dotnet/dotnet."
        exit 1
    fi
fi

"$DOTNET_CMD" publish src/JJ.RepoPack.Gui/JJ.RepoPack.Gui.csproj \
    --configuration Release \
    --runtime win-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:EnableCompressionInSingleFile=true \
    --output "$OUT_DIR"

rm -f "$OUT_DIR"/*.pdb

echo ""
echo "✔ Windows Cross-Compilation Complete!"
echo "📍 Standalone Executable created at: $OUT_DIR/JJ.RepoPack.Gui.exe"
echo "💡 You can now copy 'JJ.RepoPack.Gui.exe' to any Windows Desktop or thumb drive—no dependencies needed!"

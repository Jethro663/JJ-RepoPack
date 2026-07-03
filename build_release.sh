#!/usr/bin/env bash
set -euo pipefail

echo "=========================================="
echo "    JJ RepoPack (jjx) Release Builder     "
echo "=========================================="

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SRC_PROJ="$PROJECT_DIR/src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj"
DIST_DIR="$PROJECT_DIR/dist"

DOTNET_CMD="dotnet"
if ! command -v dotnet &> /dev/null; then
    if [ -f "$HOME/.dotnet/dotnet" ]; then
        DOTNET_CMD="$HOME/.dotnet/dotnet"
    else
        echo "Error: dotnet CLI not found in PATH or ~/.dotnet/dotnet." && exit 1
    fi
fi

rm -rf "$DIST_DIR"
mkdir -p "$DIST_DIR"

RUNTIMES=("linux-x64" "linux-arm64" "osx-x64" "osx-arm64" "win-x64")

for RID in "${RUNTIMES[@]}"; do
    echo "[*] Building standalone binary for $RID..."
    OUT_DIR="$DIST_DIR/$RID"
    
    # Run dotnet publish
    "$DOTNET_CMD" publish "$SRC_PROJ" \
        -c Release \
        -r "$RID" \
        --self-contained true \
        -p:PublishSingleFile=true \
        -p:IncludeNativeLibrariesForSelfExtract=true \
        -p:PublishReadyToRun=false \
        -o "$OUT_DIR" \
        --verbosity quiet

    # Package archives
    if [[ "$RID" == win-* ]]; then
        echo "[*] Creating zip archive for $RID..."
        if command -v zip &> /dev/null; then
            (cd "$OUT_DIR" && zip -q -9 "$DIST_DIR/jjx-$RID.zip" jjx.exe)
        else
            echo "    [i] zip command not found; leaving uncompressed in $OUT_DIR"
        fi
    else
        echo "[*] Creating tar.gz archive for $RID..."
        chmod +x "$OUT_DIR/jjx"
        tar -czf "$DIST_DIR/jjx-$RID.tar.gz" -C "$OUT_DIR" jjx
    fi
done

echo "=========================================="
echo "[+] All release builds completed in ./dist"
ls -lh "$DIST_DIR"
echo "=========================================="

#!/usr/bin/env bash
set -e

echo "🚀 Building JJ RepoPack (Linux Standalone Single-File)..."

# Ensure target directory exists
APP_DIR="$HOME/.local/share/jj-repopack"
mkdir -p "$APP_DIR"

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

# Publish self-contained single file binary
"$DOTNET_CMD" publish src/JJ.RepoPack.Gui/JJ.RepoPack.Gui.csproj \
    --configuration Release \
    --runtime linux-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    --output "$APP_DIR"

# Copy icon if available
if [ -f "Icon.jpg" ]; then
    cp "Icon.jpg" "$APP_DIR/app-icon.jpg"
elif [ -f "src/JJ.RepoPack.Gui/Assets/icon.jpg" ]; then
    cp "src/JJ.RepoPack.Gui/Assets/icon.jpg" "$APP_DIR/app-icon.jpg"
fi

# Create Desktop Entry in Application Launcher
DESKTOP_DIR="$HOME/.local/share/applications"
mkdir -p "$DESKTOP_DIR"
DESKTOP_FILE="$DESKTOP_DIR/jj-repopack.desktop"

echo "📝 Creating Start Menu / Desktop Launcher entry at $DESKTOP_FILE..."

cat <<EOF > "$DESKTOP_FILE"
[Desktop Entry]
Name=JJ RepoPack
Comment=AI-Optimized Codebase Exporter & 3D Knowledge Graph Generator
Exec=$APP_DIR/JJ.RepoPack.Gui
Icon=$APP_DIR/app-icon.jpg
Terminal=false
Type=Application
Categories=Development;Utility;
StartupNotify=true
EOF

chmod +x "$APP_DIR/JJ.RepoPack.Gui"
chmod +x "$DESKTOP_FILE"

echo ""
echo "✔ Installation Complete!"
echo "📍 Application installed to: $APP_DIR"
echo "🖥️  Start Menu entry created: $DESKTOP_FILE"
echo "💡 You can now search for 'JJ RepoPack' in your Linux Start Menu / Application Launcher!"

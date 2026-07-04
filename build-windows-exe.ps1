# Powershell script to publish JJ RepoPack as a single standalone Windows executable
$ErrorActionPreference = "Stop"

Write-Host "🚀 Building JJ RepoPack (Windows Standalone Single-File .exe)..." -ForegroundColor Cyan

$OutDir = Join-Path $PSScriptRoot "releases\windows"
if (!(Test-Path $OutDir)) {
    New-Item -ItemType Directory -Path $OutDir | Out-Null
}

dotnet publish "src\JJ.RepoPack.Gui\JJ.RepoPack.Gui.csproj" `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    --output $OutDir

Remove-Item "$OutDir\*.pdb" -ErrorAction SilentlyContinue

Write-Host ""
Write-Host "✔ Windows Build Complete!" -ForegroundColor Green
Write-Host "📍 Standalone Executable created at: $OutDir\JJ.RepoPack.Gui.exe" -ForegroundColor Yellow
Write-Host "💡 You can now drag and drop 'JJ.RepoPack.Gui.exe' directly onto your Desktop or any folder—no root repository or dependencies needed!" -ForegroundColor Cyan

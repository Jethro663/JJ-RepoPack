using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;

namespace JJ.RepoPack.Gui.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _repositoryPath = Directory.GetCurrentDirectory();

    [ObservableProperty]
    private ObservableCollection<ScannedFile> _scannedFiles = new();

    [ObservableProperty]
    private ObservableCollection<DetectedTechnology> _detectedTechnologies = new();

    [ObservableProperty]
    private int _totalFiles;

    [ObservableProperty]
    private int _totalTokens;

    [ObservableProperty]
    private int _excludedSecretsCount;

    [ObservableProperty]
    private string _selectedMode = "current_repo_state";

    [ObservableProperty]
    private List<string> _availableModes = new()
    {
        "current_repo_state",
        "ai_context",
        "bug_report",
        "architecture_review",
        "api_documentation",
        "onboarding_guide",
        "security_audit",
        "refactor_planning",
        "test_generation",
        "migration_plan",
        "performance_optimization"
    };

    [ObservableProperty]
    private string _selectedBudget = "128k";

    [ObservableProperty]
    private bool _isMindMapExportEnabled;

    [ObservableProperty]
    private List<string> _availableBudgets = new()
    {
        "unlimited",
        "300k",
        "128k",
        "32k",
        "8k"
    };

    [ObservableProperty]
    private bool _allowSecrets;

    [ObservableProperty]
    private bool _onlyChangedFiles;

    [ObservableProperty]
    private string _changedSinceRef = "HEAD~1";

    [ObservableProperty]
    private bool _includeLargeFiles;

    [ObservableProperty]
    private string _includeFilesText = "";

    [ObservableProperty]
    private string _excludeFilesText = "";

    [ObservableProperty]
    private string _fullFilesText = "";

    [ObservableProperty]
    private string _statusMessage = "Ready. Select a repository directory to scan.";

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _previewText = "Scan a repository to generate AI context preview...";

    // ── Help Panel ──
    [ObservableProperty]
    private bool _isHelpPanelOpen;

    // ── Progress Bar ──
    [ObservableProperty]
    private double _scanProgress;

    [ObservableProperty]
    private string _scanProgressText = "";

    [ObservableProperty]
    private bool _isProgressVisible;

    // ── Toast Notification ──
    [ObservableProperty]
    private string _toastMessage = "";

    [ObservableProperty]
    private string _toastType = "success"; // "success" or "error"

    [ObservableProperty]
    private bool _isToastVisible;

    private CancellationTokenSource? _toastDismissTimer;

    private ProjectInfo? _lastScanInfo;
    private RepoPackConfig? _lastConfig;

    public MainWindowViewModel()
    {
    }

    partial void OnSelectedModeChanged(string value) => UpdatePreview();
    partial void OnSelectedBudgetChanged(string value) => UpdatePreview();
    partial void OnAllowSecretsChanged(bool value) => UpdatePreview();
    partial void OnOnlyChangedFilesChanged(bool value) => UpdatePreview();

    [RelayCommand]
    public void ToggleHelpPanel()
    {
        IsHelpPanelOpen = !IsHelpPanelOpen;
    }

    public async void ShowToast(string message, string type = "success")
    {
        // Cancel any existing dismiss timer
        _toastDismissTimer?.Cancel();
        _toastDismissTimer?.Dispose();

        ToastMessage = message;
        ToastType = type;
        IsToastVisible = true;

        _toastDismissTimer = new CancellationTokenSource();
        try
        {
            await Task.Delay(3500, _toastDismissTimer.Token);
            IsToastVisible = false;
        }
        catch (TaskCanceledException)
        {
            // Timer was cancelled (new toast replaced it), ignore
        }
    }

    [RelayCommand]
    public void DismissToast()
    {
        _toastDismissTimer?.Cancel();
        IsToastVisible = false;
    }

    [RelayCommand]
    public async Task ScanAsync()
    {
        if (string.IsNullOrWhiteSpace(RepositoryPath) || !Directory.Exists(RepositoryPath))
        {
            ShowToast("Invalid directory path.", "error");
            return;
        }

        IsBusy = true;
        IsProgressVisible = true;
        ScanProgress = 0;
        ScanProgressText = "Initializing scan...";
        StatusMessage = "Scanning repository codebase and analyzing stack...";
        ScannedFiles.Clear();
        DetectedTechnologies.Clear();

        try
        {
            ScanProgress = 10;
            ScanProgressText = "Loading configuration...";
            _lastConfig = await ConfigLoader.LoadFromDirectoryAsync(RepositoryPath);
            var options = ConfigLoader.CreateScanOptions(_lastConfig, RepositoryPath);

            if (!string.IsNullOrEmpty(_lastConfig.DefaultMode) && SelectedMode == "current_repo_state")
            {
                SelectedMode = _lastConfig.DefaultMode;
            }
            if (!string.IsNullOrEmpty(_lastConfig.DefaultBudget) && SelectedBudget == "128k")
            {
                SelectedBudget = _lastConfig.DefaultBudget;
            }

            if (AllowSecrets)
            {
                options.AllowSecrets = true;
                options.ExcludeSensitiveFiles = false;
            }
            if (OnlyChangedFiles)
            {
                options.OnlyChangedFiles = true;
                options.ChangedSinceRef = ChangedSinceRef;
            }
            if (IncludeLargeFiles) options.IncludeLargeFiles = true;

            if (!string.IsNullOrWhiteSpace(IncludeFilesText))
            {
                foreach (var f in IncludeFilesText.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    options.IncludeFiles.Add(f.Trim().Replace('\\', '/'));
            }
            if (!string.IsNullOrWhiteSpace(ExcludeFilesText))
            {
                foreach (var f in ExcludeFilesText.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    options.ExcludeFiles.Add(f.Trim().Replace('\\', '/'));
            }
            if (!string.IsNullOrWhiteSpace(FullFilesText))
            {
                foreach (var f in FullFilesText.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    options.FullFilePaths.Add(f.Trim().Replace('\\', '/'));
            }

            ScanProgress = 30;
            ScanProgressText = "Scanning files & analyzing stack...";

            var scanner = new RepositoryScanner(options);
            _lastScanInfo = await scanner.ScanAsync();

            ScanProgress = 70;
            ScanProgressText = "Processing results...";

            TotalFiles = _lastScanInfo.TotalFiles;
            TotalTokens = _lastScanInfo.EstimatedTokens;
            ExcludedSecretsCount = _lastScanInfo.ExcludedSensitiveFiles.Count;

            foreach (var tech in _lastScanInfo.DetectedTechnologies)
            {
                DetectedTechnologies.Add(tech);
            }

            foreach (var file in _lastScanInfo.Files.OrderByDescending(f => f.ImportanceScore))
            {
                ScannedFiles.Add(file);
            }

            ScanProgress = 100;
            ScanProgressText = "Complete!";

            StatusMessage = $"Scan complete! Found {TotalFiles} files (~{TotalTokens:N0} tokens).";
            ShowToast($"Scan complete — {TotalFiles} files, ~{TotalTokens:N0} tokens", "success");
            UpdatePreview();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Scan failed: {ex.Message}";
            ShowToast($"Scan failed: {ex.Message}", "error");
        }
        finally
        {
            IsBusy = false;
            // Keep progress visible briefly after completion for visual feedback
            await Task.Delay(800);
            IsProgressVisible = false;
        }
    }

    [RelayCommand]
    public async Task ExportAsync()
    {
        if (_lastScanInfo == null)
        {
            await ScanAsync();
            if (_lastScanInfo == null) return;
        }

        IsBusy = true;
        IsProgressVisible = true;
        ScanProgress = 0;
        ScanProgressText = "Preparing export...";
        StatusMessage = $"Generating export ({SelectedMode}, {SelectedBudget})...";

        try
        {
            ScanProgress = 20;
            ScanProgressText = "Building context pack...";

            var exportOpts = _lastConfig != null ? ConfigLoader.CreateExportOptions(_lastConfig) : new ExportOptions();
            exportOpts.ExportMode = SelectedMode;
            exportOpts.TokenBudget = SelectedBudget;
            exportOpts.OutputPath = Path.Combine(RepositoryPath, $"JJ_EXPORT_{SelectedMode.ToUpperInvariant()}.md");
            if (AllowSecrets) exportOpts.AllowSecrets = true;
            if (OnlyChangedFiles)
            {
                exportOpts.OnlyChangedFiles = true;
                exportOpts.ChangedSinceRef = ChangedSinceRef;
            }

            ScanProgress = 50;
            ScanProgressText = "Writing export file...";

            if (IsMindMapExportEnabled)
            {
                exportOpts.Format = "obsidian";
                var vaultPath = Path.Combine(RepositoryPath, $"JJ_EXPORT_VAULT_{SelectedMode.ToUpperInvariant()}");
                exportOpts.OutputDir = vaultPath;
                var graphExporter = new ObsidianGraphExporter();
                await graphExporter.ExportGraphAsync(_lastScanInfo, vaultPath, exportOpts);

                ScanProgress = 100;
                ScanProgressText = "3D Mind Map Export complete!";
                StatusMessage = $"✔ 🧠 3D Mind Map Exported to: {vaultPath}";
                ShowToast($"Mind Map Exported to {Path.GetFileName(vaultPath)}", "success");
            }
            else
            {
                var exporter = new MarkdownExporter(exportOpts);
                await exporter.ExportToFileAsync(_lastScanInfo);

                ScanProgress = 100;
                ScanProgressText = "Export complete!";
                StatusMessage = $"✔ Exported to: {exportOpts.OutputPath}";
                ShowToast($"Exported to {Path.GetFileName(exportOpts.OutputPath)}", "success");
            }

            UpdatePreview();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Export failed: {ex.Message}";
            ShowToast($"Export failed: {ex.Message}", "error");
        }
        finally
        {
            IsBusy = false;
            await Task.Delay(800);
            IsProgressVisible = false;
        }
    }

    public void UpdatePreview()
    {
        if (_lastScanInfo == null) return;
        var exportOpts = _lastConfig != null ? ConfigLoader.CreateExportOptions(_lastConfig) : new ExportOptions();
        exportOpts.ExportMode = SelectedMode;
        exportOpts.TokenBudget = SelectedBudget;
        if (AllowSecrets) exportOpts.AllowSecrets = true;
        if (OnlyChangedFiles)
        {
            exportOpts.OnlyChangedFiles = true;
            exportOpts.ChangedSinceRef = ChangedSinceRef;
        }
        PreviewText = TemplateEngine.RenderTemplate(_lastScanInfo, exportOpts);
    }
}

using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using JJ.RepoPack.Gui.ViewModels;

namespace JJ.RepoPack.Gui.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var browseBtn = this.FindControl<Button>("BrowseButton");
        if (browseBtn != null)
        {
            browseBtn.Click += BrowseButton_Click;
        }

        var copyBtn = this.FindControl<Button>("CopyButton");
        if (copyBtn != null)
        {
            copyBtn.Click += CopyButton_Click;
        }

        // Help backdrop click → close help panel
        var helpBackdrop = this.FindControl<Border>("HelpBackdrop");
        if (helpBackdrop != null)
        {
            helpBackdrop.PointerPressed += HelpBackdrop_PointerPressed;
        }

        // Update toast icon color when ToastType changes
        if (DataContext is MainWindowViewModel vm)
        {
            vm.PropertyChanged += ViewModel_PropertyChanged;
        }

        // Also hook DataContextChanged for cases where DataContext is set after construction
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainWindowViewModel newVm)
            {
                newVm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender is not MainWindowViewModel vm) return;

        if (e.PropertyName == nameof(MainWindowViewModel.ToastType) ||
            e.PropertyName == nameof(MainWindowViewModel.IsToastVisible))
        {
            Dispatcher.UIThread.Post(() => UpdateToastStyle(vm));
        }
    }

    private void UpdateToastStyle(MainWindowViewModel vm)
    {
        var toastIcon = this.FindControl<TextBlock>("ToastIcon");
        var toastBanner = this.FindControl<Border>("ToastBanner");
        if (toastIcon == null || toastBanner == null) return;

        if (vm.ToastType == "error")
        {
            toastIcon.Text = "✗";
            toastIcon.Foreground = new SolidColorBrush(Color.Parse("#FB7185"));
            toastBanner.BorderBrush = new SolidColorBrush(Color.Parse("#FB7185"));
        }
        else
        {
            toastIcon.Text = "✓";
            toastIcon.Foreground = new SolidColorBrush(Color.Parse("#34D399"));
            toastBanner.BorderBrush = new SolidColorBrush(Color.Parse("#2A3441"));
        }
    }

    private async void BrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Select Repository Root Directory",
                AllowMultiple = false
            });

            var folder = folders.FirstOrDefault();
            if (folder != null && folder.TryGetLocalPath() is { } path)
            {
                vm.RepositoryPath = path;
                await vm.ScanCommand.ExecuteAsync(null);
            }
        }
    }

    private async void CopyButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm && Clipboard != null)
        {
            await Clipboard.SetTextAsync(vm.PreviewText);
            vm.ShowToast("Copied to clipboard!", "success");
        }
    }

    private void HelpBackdrop_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.IsHelpPanelOpen = false;
        }
    }
}
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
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
            vm.StatusMessage = "✔ Preview copied to clipboard!";
        }
    }
}

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using LargeFilesFinder.Models;
using LargeFilesFinder.Services;

namespace LargeFilesFinder.Views;

public partial class MainWindow : ShadUI.Window
{
    private readonly FileScannerService _scanner = new();

    private CancellationTokenSource? _cts;

    public ObservableCollection<FileItem> Files { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        MinimumSizeComboBox.ItemsSource = new[]
        {
            new FileSizeOption("Small (>=100 MB)", 100),
            new FileSizeOption("Large (>=500 MB)", 500),
            new FileSizeOption("Huge (>=1,000 MB)", 1000)
        };
        MinimumSizeComboBox.SelectedIndex = 1;
    }

    private sealed record FileSizeOption(string Label, long MinimumSizeMb)
    {
        public override string ToString() => Label;
    }

    private async void BrowseFolder_Click(
        object? sender, RoutedEventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                Title = "Select folder to scan",
                AllowMultiple = false
            });

        if (folders.Count > 0)
        {
            var localPath = folders[0].TryGetLocalPath();
            FolderTextBox.Text = localPath;

            if (string.IsNullOrWhiteSpace(localPath))
                StatusText.Text = "The selected folder is not accessible from the local filesystem.";
        }
    }

    private async void Scan_Click(
        object? sender, RoutedEventArgs e)
    {
        var folder = FolderTextBox.Text?.Trim();

        if (string.IsNullOrWhiteSpace(folder) ||
            !Directory.Exists(folder))
        {
            StatusText.Text = "Please select a valid folder.";
            return;
        }

        if (MinimumSizeComboBox.SelectedItem is FileSizeOption sizeOption)
        {
            var minimumSize = sizeOption.MinimumSizeMb * 1024 * 1024;

            Files.Clear();
            ResultsText.Text = "Scanning...";

            _cts = new CancellationTokenSource();

            ScanButton.IsEnabled = false;
            CancelButton.IsEnabled = true;
            ScanBusyArea.IsBusy = true;

            try
            {
                var progress = new Progress<int>(count =>
                {
                    StatusText.Text = $"Scanned {count:N0} files...";
                });

                var results = await _scanner.ScanAsync(
                    folder,
                    minimumSize,
                    progress,
                    _cts.Token);

                foreach (var file in results)
                {
                    file.PropertyChanged += File_PropertyChanged;
                    Files.Add(file);
                }

                ResultsText.Text =
                    $"{Files.Count:N0} files found";

                StatusText.Text = "Scan completed.";
            }
            catch (OperationCanceledException)
            {
                StatusText.Text = "Scan cancelled.";
                ResultsText.Text = $"{Files.Count:N0} files found";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error: {ex.Message}";
            }
            finally
            {
                ScanBusyArea.IsBusy = false;
                ScanButton.IsEnabled = true;
                CancelButton.IsEnabled = false;

                _cts?.Dispose();
                _cts = null;
            }
        }
        else
        {
            StatusText.Text = "Select a minimum file size.";
            return;
        }
    }

    private void Cancel_Click(
        object? sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
    }

    private void SelectAll_Click(
        object? sender, RoutedEventArgs e)
    {
        var selected = SelectAllCheckBox.IsChecked == true;

        foreach (var file in Files)
            file.IsSelected = selected;

        UpdateSelection();
    }

    private void File_PropertyChanged(
        object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FileItem.IsSelected))
            UpdateSelection();
    }

    private void UpdateSelection()
    {
        var selected = Files.Count(f => f.IsSelected);

        ResultsText.Text =
            $"{Files.Count:N0} files found · " +
            $"{selected:N0} selected";
    }

    private async void DeleteSelected_Click(
        object? sender, RoutedEventArgs e)
    {
        var selectedFiles = Files
            .Where(f => f.IsSelected)
            .ToList();

        if (selectedFiles.Count == 0)
        {
            StatusText.Text = "Select at least one file.";
            return;
        }

        var confirmed = await ConfirmDeleteAsync(
            selectedFiles.Count);

        if (!confirmed)
            return;

        var deleted = 0;
        var errors = 0;

        foreach (var file in selectedFiles)
        {
            try
            {
                // Check existence immediately before deletion.
                if (File.Exists(file.FullPath))
                    File.Delete(file.FullPath);

                file.PropertyChanged -= File_PropertyChanged;
                Files.Remove(file);
                deleted++;
            }
            catch (Exception ex) when (
                ex is IOException or
                UnauthorizedAccessException)
            {
                errors++;
            }
        }

        ResultsText.Text = $"{Files.Count:N0} files remaining";

        StatusText.Text =
            $"Deleted: {deleted} · Failed: {errors}";
    }

    private async Task<bool> ConfirmDeleteAsync(int count)
    {
        var dialog = new ConfirmationWindow
        {
            Title = "Confirm deletion",
            Width = 380,
            Height = 190,
            WindowStartupLocation =
                WindowStartupLocation.CenterOwner,
            CanResize = false
        };

		var yes = new Button
		{
			Content = "Delete files",
			Classes = { "Destructive" },
			HorizontalAlignment =
				Avalonia.Layout.HorizontalAlignment.Right
		};

		var no = new Button
		{
			Content = "Cancel",
			Classes = { "Secondary" },
			HorizontalAlignment =
				Avalonia.Layout.HorizontalAlignment.Right
		};

		yes.Click += (_, _) => dialog.Close(true);
        no.Click += (_, _) => dialog.Close(false);

        dialog.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20),
            Spacing = 18,
            Children =
            {
                new TextBlock
                {
                    Text = $"Are you sure you want to delete {count} files?",
                    TextWrapping =
                        Avalonia.Media.TextWrapping.Wrap,
                    FontSize = 16
                },
                new TextBlock
                {
                    Text = "This action cannot be undone.",
                    Opacity = 0.65
                },
                new StackPanel
                {
                    Orientation =
                        Avalonia.Layout.Orientation.Horizontal,
                    HorizontalAlignment =
                        Avalonia.Layout.HorizontalAlignment.Right,
                    Spacing = 10,
                    Children = { no, yes }
                }
            }
        };

        return await dialog.ShowDialog<bool>(this);
    }

    private sealed class ConfirmationWindow : ShadUI.Window
    {
    }
}

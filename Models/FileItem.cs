
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace LargeFilesFinder.Models;

public sealed class FileItem : INotifyPropertyChanged
{
    private bool _isSelected;

    public string Name { get; init; } = string.Empty;
    public string FullPath { get; init; } = string.Empty;
    public long Size { get; init; }
    public DateTime LastModified { get; init; }

    public string Directory =>
        Path.GetDirectoryName(FullPath) ?? string.Empty;

    public string FormattedSize =>
        Size >= 1024L * 1024 * 1024
            ? $"{Size / 1024d / 1024 / 1024:N2} GB"
            : $"{Size / 1024d / 1024:N2} MB";

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propertyName));
    }
}

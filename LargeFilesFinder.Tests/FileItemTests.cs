using LargeFilesFinder.Models;
using Xunit;

namespace LargeFilesFinder.Tests;

public sealed class FileItemTests
{
    [Fact]
    public void Directory_ReturnsParentDirectoryOfFullPath()
    {
        var item = new FileItem
        {
            FullPath = Path.Combine("root", "nested", "file.bin")
        };

        Assert.Equal(Path.GetDirectoryName(item.FullPath), item.Directory);
    }

    [Theory]
    [InlineData(10L * 1024 * 1024, " MB")]
    [InlineData(2L * 1024 * 1024 * 1024, " GB")]
    public void FormattedSize_UsesExpectedUnit(long size, string unitSuffix)
    {
        var item = new FileItem { Size = size };

        Assert.EndsWith(unitSuffix, item.FormattedSize);
    }

    [Fact]
    public void IsSelected_RaisesPropertyChangedOnlyWhenValueChanges()
    {
        var item = new FileItem();
        var changedProperties = new List<string?>();
        item.PropertyChanged += (_, args) => changedProperties.Add(args.PropertyName);

        item.IsSelected = true;
        item.IsSelected = true;
        item.IsSelected = false;

        Assert.Equal(
            new[] { nameof(FileItem.IsSelected), nameof(FileItem.IsSelected) },
            changedProperties);
    }
}
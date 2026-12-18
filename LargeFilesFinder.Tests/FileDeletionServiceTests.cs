using LargeFilesFinder.Models;
using LargeFilesFinder.Services;
using Xunit;

namespace LargeFilesFinder.Tests;

public sealed class FileDeletionServiceTests : IDisposable
{
    private readonly string _rootPath = Path.Combine(
        Path.GetTempPath(),
        $"LargeFilesFinder.DeleteTests-{Guid.NewGuid():N}");

    public FileDeletionServiceTests()
    {
        Directory.CreateDirectory(_rootPath);
    }

    [Fact]
    public void Delete_RemovesExistingFilesAndReturnsTheirItems()
    {
        var firstPath = CreateFile("first.bin");
        var secondPath = CreateFile("second.bin");
        var firstItem = new FileItem { FullPath = firstPath };
        var secondItem = new FileItem { FullPath = secondPath };
        var service = new FileDeletionService();

        var result = service.Delete(new[] { firstItem, secondItem });

        Assert.Equal(2, result.DeletedCount);
        Assert.Equal(0, result.FailedCount);
        Assert.Equal(new[] { firstItem, secondItem }, result.DeletedFiles);
        Assert.False(File.Exists(firstPath));
        Assert.False(File.Exists(secondPath));
    }

    [Fact]
    public void Delete_ReportsNoFilesForAnEmptySelection()
    {
        var service = new FileDeletionService();

        var result = service.Delete(Array.Empty<FileItem>());

        Assert.Empty(result.DeletedFiles);
        Assert.Equal(0, result.DeletedCount);
        Assert.Equal(0, result.FailedCount);
    }

    public void Dispose()
    {
        if (Directory.Exists(_rootPath))
            Directory.Delete(_rootPath, recursive: true);
    }

    private string CreateFile(string name)
    {
        var path = Path.Combine(_rootPath, name);
        File.WriteAllBytes(path, new byte[] { 1 });
        return path;
    }
}
using LargeFilesFinder.Services;
using Xunit;

namespace LargeFilesFinder.Tests;

public sealed class FileScannerServiceTests : IDisposable
{
    private readonly string _rootPath = Path.Combine(
        Path.GetTempPath(),
        $"LargeFilesFinder.Tests-{Guid.NewGuid():N}");

    public FileScannerServiceTests()
    {
        Directory.CreateDirectory(_rootPath);
    }

    [Fact]
    public async Task ScanAsync_FindsQualifyingFilesRecursivelyAndSortsBySize()
    {
        var nestedFolder = Directory.CreateDirectory(
            Path.Combine(_rootPath, "nested"));
        var largestPath = Path.Combine(nestedFolder.FullName, "largest.bin");
        var smallerPath = Path.Combine(_rootPath, "smaller.bin");
        var belowThresholdPath = Path.Combine(_rootPath, "small.bin");

        File.WriteAllBytes(largestPath, new byte[50]);
        File.WriteAllBytes(smallerPath, new byte[10]);
        File.WriteAllBytes(belowThresholdPath, new byte[4]);

        var scanner = new FileScannerService();

        var results = await scanner.ScanAsync(
            _rootPath,
            minimumSize: 5,
            progress: null,
            CancellationToken.None);

        Assert.Equal(new[] { largestPath, smallerPath },
            results.Select(file => file.FullPath));
        Assert.Equal("largest.bin", results[0].Name);
        Assert.Equal(50, results[0].Size);
        Assert.Equal(Path.GetFullPath(nestedFolder.FullName), results[0].Directory);
        Assert.DoesNotContain(results, file => file.FullPath == belowThresholdPath);
    }

    [Fact]
    public async Task ScanAsync_ReportsTotalFilesScannedIncludingFilteredFiles()
    {
        File.WriteAllBytes(Path.Combine(_rootPath, "included.bin"), new byte[10]);
        File.WriteAllBytes(Path.Combine(_rootPath, "filtered.bin"), new byte[2]);
        var progress = new RecordingProgress();
        var scanner = new FileScannerService();

        var results = await scanner.ScanAsync(
            _rootPath,
            minimumSize: 5,
            progress,
            CancellationToken.None);

        Assert.Single(results);
        Assert.Equal(new[] { 2 }, progress.Values);
    }

    [Fact]
    public async Task ScanAsync_ThrowsWhenCanceledBeforeScanning()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var scanner = new FileScannerService();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            scanner.ScanAsync(
                _rootPath,
                minimumSize: 0,
                progress: null,
                cancellation.Token));
    }

    [Fact]
    public async Task ScanAsync_ThrowsWhenRootPathDoesNotExist()
    {
        var missingPath = Path.Combine(_rootPath, "missing");
        var scanner = new FileScannerService();

        await Assert.ThrowsAsync<DirectoryNotFoundException>(() =>
            scanner.ScanAsync(
                missingPath,
                minimumSize: 0,
                progress: null,
                CancellationToken.None));
    }

    public void Dispose()
    {
        if (Directory.Exists(_rootPath))
            Directory.Delete(_rootPath, recursive: true);
    }

    private sealed class RecordingProgress : IProgress<int>
    {
        public List<int> Values { get; } = new();

        public void Report(int value) => Values.Add(value);
    }
}
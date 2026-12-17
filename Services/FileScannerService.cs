
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LargeFilesFinder.Models;

namespace LargeFilesFinder.Services;

public sealed class FileScannerService
{
    public async Task<List<FileItem>> ScanAsync(
        string rootPath,
        long minimumSize,
        IProgress<int>? progress,
        CancellationToken cancellationToken)
    {
        return await Task.Run(() =>
        {
            var results = new List<FileItem>();
            var scanned = 0;

            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                ReturnSpecialDirectories = false,
                AttributesToSkip = FileAttributes.ReparsePoint
            };

            foreach (var file in Directory.EnumerateFiles(
                         rootPath, "*", options))
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    var info = new FileInfo(file);

                    if (info.Exists && info.Length >= minimumSize)
                    {
                        results.Add(new FileItem
                        {
                            Name = info.Name,
                            FullPath = info.FullName,
                            Size = info.Length,
                            LastModified = info.LastWriteTime
                        });
                    }
                }
                catch (IOException)
                {
                    // File may have disappeared or become inaccessible.
                }
                catch (UnauthorizedAccessException)
                {
                    // Skip files without permission.
                }

                scanned++;

                if (scanned % 1000 == 0)
                    progress?.Report(scanned);
            }

            progress?.Report(scanned);

            return results
                .OrderByDescending(f => f.Size)
                .ToList();

        }, cancellationToken);
    }
}

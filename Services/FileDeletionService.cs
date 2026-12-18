using System;
using System.Collections.Generic;
using System.IO;
using LargeFilesFinder.Models;

namespace LargeFilesFinder.Services;

public sealed class FileDeletionService
{
    public FileDeletionResult Delete(IEnumerable<FileItem> files)
    {
        var deletedFiles = new List<FileItem>();
        var failedCount = 0;

        foreach (var file in files)
        {
            try
            {
                if (File.Exists(file.FullPath))
                    File.Delete(file.FullPath);

                deletedFiles.Add(file);
            }
            catch (IOException)
            {
                failedCount++;
            }
            catch (UnauthorizedAccessException)
            {
                failedCount++;
            }
        }

        return new FileDeletionResult(deletedFiles, failedCount);
    }
}

public sealed record FileDeletionResult(
    IReadOnlyList<FileItem> DeletedFiles,
    int FailedCount)
{
    public int DeletedCount => DeletedFiles.Count;
}
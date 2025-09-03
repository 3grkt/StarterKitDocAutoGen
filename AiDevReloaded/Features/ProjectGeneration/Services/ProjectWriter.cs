using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Services;

public class ProjectWriter : IProjectWriter
{
    private readonly ILogger<ProjectWriter> _logger;

    public ProjectWriter(ILogger<ProjectWriter> logger)
    {
        _logger = logger;
    }

    public string CreateTempProjectDirectory()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"proj_{Path.GetRandomFileName()}");
        Directory.CreateDirectory(tempDir);
        _logger.LogInformation("Created temporary project directory: {TempDir}", tempDir);
        return tempDir;
    }

    public async Task WriteFileAsync(string rootDir, string filePath, string content)
    {
        var fullPath = Path.Combine(rootDir, filePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
        await File.WriteAllTextAsync(fullPath, content);
    }

    public async Task<byte[]> ZipDirectoryAsync(string directoryPath, string projectType)
    {
        var zipFileName = $"{projectType}_{Guid.NewGuid()}.zip";
        var zipPath = Path.Combine(Path.GetTempPath(), zipFileName);

        ZipFile.CreateFromDirectory(directoryPath, zipPath);

        var fileBytes = await File.ReadAllBytesAsync(zipPath);

        // Clean up the temporary zip file
        try
        {
            File.Delete(zipPath);
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "Error deleting temporary zip file: {ZipPath}", zipPath);
        }

        return fileBytes;
    }

    public void Cleanup(string directoryPath)
    {
        try
        {
            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath, recursive: true);
                _logger.LogInformation("Cleaned up temporary project directory: {DirectoryPath}", directoryPath);
            }
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "Error during cleanup of directory: {DirectoryPath}", directoryPath);
        }
    }
}

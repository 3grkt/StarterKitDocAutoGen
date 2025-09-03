using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Abstractions;

public interface IProjectWriter
{
    string CreateTempProjectDirectory();
    Task WriteFileAsync(string rootDir, string filePath, string content);
    Task<byte[]> ZipDirectoryAsync(string directoryPath, string projectType);
    void Cleanup(string directoryPath);
}

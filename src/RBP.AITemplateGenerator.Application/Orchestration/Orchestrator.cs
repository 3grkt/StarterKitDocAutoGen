using RBP.AITemplateGenerator.Application.DTOs;
using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace RBP.AITemplateGenerator.Application.Orchestration
{
    public class Orchestrator : IOrchestrator
    {
        public Task<byte[]> GenerateProjectAsync(GenerationRequest request)
        {
            // TODO: Implement the logic to trigger the agent workflow to generate the project.
            // For now, we will just zip the current project and return it.

            var currentDir = Directory.GetCurrentDirectory();
            var solutionDir = Directory.GetParent(currentDir)?.Parent?.Parent?.Parent?.FullName;

            if (solutionDir == null)
            {
                // Handle the case where the solution directory cannot be found
                throw new DirectoryNotFoundException("Could not determine the solution directory.");
            }

            var projectPath = Path.Combine(solutionDir, "src", "RBP.AITemplateGenerator");
            var zipName = $"{request.ProjectName}.zip";
            var zipPath = Path.Combine(Path.GetTempPath(), zipName);

            if (System.IO.File.Exists(zipPath))
            {
                System.IO.File.Delete(zipPath);
            }

            ZipFile.CreateFromDirectory(projectPath, zipPath);

            var memory = new MemoryStream();
            using (var stream = new FileStream(zipPath, FileMode.Open))
            {
                stream.CopyTo(memory);
            }
            memory.Position = 0;

            return Task.FromResult(memory.ToArray());
        }
    }
}

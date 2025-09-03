using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using AiDevReloaded.Features.ProjectGeneration.Configuration;
using AiDevReloaded.Features.ProjectGeneration.Models;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Services;

public class ProjectOrchestrator : IProjectOrchestrator
{
    private readonly IPlannerAgent _plannerAgent;
    private readonly IGeneratorAgent _generatorAgent;
    private readonly IProjectWriter _projectWriter;
    private readonly NamingConventions _namingConventions;
    private readonly ILogger<ProjectOrchestrator> _logger;

    public ProjectOrchestrator(
        IPlannerAgent plannerAgent,
        IGeneratorAgent generatorAgent,
        IProjectWriter projectWriter,
        NamingConventions namingConventions,
        ILogger<ProjectOrchestrator> logger)
    {
        _plannerAgent = plannerAgent;
        _generatorAgent = generatorAgent;
        _projectWriter = projectWriter;
        _namingConventions = namingConventions;
        _logger = logger;
    }

    public async Task<byte[]> GenerateProjectAsync(GenerateProjectRequest request)
    {
        var tempProjectDir = _projectWriter.CreateTempProjectDirectory();

        try
        {
            // 1. Get the plan from the Planner Agent
            var filePlan = await _plannerAgent.GetPlanAsync(request, _namingConventions);
            _logger.LogInformation("Plan received with {FileCount} files.", filePlan.Count);

            // 2. Generate each file using the Generator Agent
            foreach (var filePath in filePlan)
            {
                var fileContent = await _generatorAgent.GenerateFileAsync(request, _namingConventions, filePath, filePlan);
                await _projectWriter.WriteFileAsync(tempProjectDir, filePath, fileContent);
            }

            // 3. Zip the generated project
            var zipBytes = await _projectWriter.ZipDirectoryAsync(tempProjectDir, request.ProjectType);
            return zipBytes;
        }
        finally
        {
            // 4. Clean up the temporary directory
            _projectWriter.Cleanup(tempProjectDir);
        }
    }
}

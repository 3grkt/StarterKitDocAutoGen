using AiDevReloaded.Features.ProjectGeneration.Configuration;
using AiDevReloaded.Features.ProjectGeneration.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Abstractions;

public interface IGeneratorAgent
{
    Task<string> GenerateFileAsync(
        GenerateProjectRequest request,
        NamingConventions conventions,
        string filePath,
        List<string> fullPlan);
}

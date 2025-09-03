using AiDevReloaded.Features.ProjectGeneration.Configuration;
using AiDevReloaded.Features.ProjectGeneration.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Abstractions;

public interface IPlannerAgent
{
    Task<List<string>> GetPlanAsync(GenerateProjectRequest request, NamingConventions conventions);
}

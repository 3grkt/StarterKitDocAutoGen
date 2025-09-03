using AiDevReloaded.Features.ProjectGeneration.Models;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Abstractions;

public interface IProjectOrchestrator
{
    Task<byte[]> GenerateProjectAsync(GenerateProjectRequest request);
}

using System.Threading.Tasks;
using RBP.AITemplateGenerator.Application.DTOs;

namespace RBP.AITemplateGenerator.Application.Orchestration
{
    public interface IOrchestrator
    {
        Task<byte[]> GenerateProjectAsync(GenerationRequest request);
    }
}

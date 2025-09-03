using Microsoft.SemanticKernel;

namespace AiDevReloaded.Features.ProjectGeneration.Abstractions;

public interface IKernelFactory
{
    Kernel CreateKernel();
}

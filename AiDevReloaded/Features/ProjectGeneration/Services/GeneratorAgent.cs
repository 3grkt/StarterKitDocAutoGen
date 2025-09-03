using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using AiDevReloaded.Features.ProjectGeneration.Configuration;
using AiDevReloaded.Features.ProjectGeneration.Models;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Services;

public class GeneratorAgent : IGeneratorAgent
{
    private readonly Kernel _kernel;
    private readonly ILogger<GeneratorAgent> _logger;

    public GeneratorAgent(Kernel kernel, ILogger<GeneratorAgent> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    public async Task<string> GenerateFileAsync(
        GenerateProjectRequest request,
        NamingConventions conventions,
        string filePath,
        List<string> fullPlan)
    {
        _logger.LogInformation("Generating file: {FilePath}", filePath);

        var generatorPrompt = await File.ReadAllTextAsync("Prompts/generator_prompt.txt");
        var generator = _kernel.CreateFunctionFromPrompt(generatorPrompt);

        var generatorArgs = new KernelArguments
        {
            ["file_path"] = filePath,
            ["file_list"] = string.Join("\n", fullPlan),
            ["dotnet_conventions"] = string.Join(", ", conventions.Dotnet ?? []),
            ["additional_requirements"] = request.AdditionalRequirements ?? "None"
        };

        var generatedResult = await _kernel.InvokeAsync(generator, generatorArgs);
        return generatedResult.GetValue<string>() ?? "";
    }
}

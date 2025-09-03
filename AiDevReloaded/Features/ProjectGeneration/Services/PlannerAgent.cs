using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using AiDevReloaded.Features.ProjectGeneration.Configuration;
using AiDevReloaded.Features.ProjectGeneration.Models;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace AiDevReloaded.Features.ProjectGeneration.Services;

public class PlannerAgent : IPlannerAgent
{
    private readonly Kernel _kernel;
    private readonly ILogger<PlannerAgent> _logger;

    public PlannerAgent(Kernel kernel, ILogger<PlannerAgent> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    public async Task<List<string>> GetPlanAsync(GenerateProjectRequest request, NamingConventions conventions)
    {
        // For now, we only support AspNetCoreApi. This can be expanded with a factory or strategy pattern.
        if (!request.ProjectType.Equals("AspNetCoreApi", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException($"Project type '{request.ProjectType}' is not supported.");
        }

        var plannerPrompt = await File.ReadAllTextAsync("Prompts/planner_prompt.txt");
        var plannerArgs = new KernelArguments { ["dotnet_conventions"] = string.Join(", ", conventions.Dotnet ?? []) };
        var planner = _kernel.CreateFunctionFromPrompt(plannerPrompt);
        var planResult = await _kernel.InvokeAsync(planner, plannerArgs);
        var fileListJson = planResult.GetValue<string>();

        if (string.IsNullOrWhiteSpace(fileListJson))
        {
            _logger.LogError("Planner Agent failed to generate a file list.");
            throw new InvalidOperationException("Planner Agent failed to generate a file list.");
        }

        _logger.LogInformation("Planner Agent Raw Output: {FileListJson}", fileListJson);

        try
        {
            var fileList = JsonSerializer.Deserialize<List<string>>(fileListJson.Trim());
            return fileList ?? new List<string>();
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize planner output. Raw output was: {FileListJson}", fileListJson);
            throw new JsonException($"Planner Agent produced invalid JSON. {ex.Message}", ex);
        }
    }
}

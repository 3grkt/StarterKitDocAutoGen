using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using AiDevReloaded.Features.ProjectGeneration.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AiDevReloaded.Endpoints;

public static class ProjectEndpoints
{
    public static WebApplication MapProjectEndpoints(this WebApplication app)
    {
        app.MapPost("/api/v1/projects/generate",
            async (GenerateProjectRequest request, IProjectOrchestrator orchestrator, ILogger<Program> logger) =>
        {
            try
            {
                var zipBytes = await orchestrator.GenerateProjectAsync(request);
                var zipFileName = $"{request.ProjectType}_{Guid.NewGuid()}.zip";
                return Results.File(zipBytes, "application/zip", zipFileName);
            }
            catch (NotSupportedException ex)
            {
                logger.LogWarning(ex, "Unsupported project type requested: {ProjectType}", request.ProjectType);
                return Results.BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An unexpected error occurred during project generation.");
                return Results.Problem("An unexpected error occurred. Please try again later.");
            }
        })
        .WithName("GenerateProject")
        .WithOpenApi();

        return app;
    }
}

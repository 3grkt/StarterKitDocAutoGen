namespace AiDevReloaded.Features.ProjectGeneration.Models;

public class GenerateProjectRequest
{
    public required string ProjectType { get; set; }
    public string? AdditionalRequirements { get; set; }
}

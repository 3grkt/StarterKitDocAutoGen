using System.Collections.Generic;

namespace RBP.AITemplateGenerator.Application.DTOs
{
    public class GenerationRequest
    {
        public string ProjectName { get; set; } = string.Empty;
        public List<string> AdditionalRequirements { get; set; } = new List<string>();
    }
}

using Xunit;
using RBP.AITemplateGenerator.Application.Orchestration;
using RBP.AITemplateGenerator.Application.DTOs;
using System.Threading.Tasks;

namespace RBP.AITemplateGenerator.Tests.Orchestration
{
    public class OrchestratorTests
    {
        [Fact]
        public async Task GenerateProjectAsync_ReturnsByteArray()
        {
            // Arrange
            var orchestrator = new Orchestrator();
            var request = new GenerationRequest
            {
                ProjectName = "TestProject",
                AdditionalRequirements = new System.Collections.Generic.List<string> { "Use MediatR" }
            };

            // Act
            var result = await orchestrator.GenerateProjectAsync(request);

            // Assert
            Assert.IsType<byte[]>(result);
            Assert.True(result.Length > 0);
        }
    }
}

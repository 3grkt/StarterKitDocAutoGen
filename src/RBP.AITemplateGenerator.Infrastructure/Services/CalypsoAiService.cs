using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RBP.AITemplateGenerator.Application.Interfaces;

namespace RBP.AITemplateGenerator.Infrastructure.Services
{
    public class CalypsoAiService : ICalypsoAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _calypsoAiEndpoint;
        private readonly ILogger<CalypsoAiService> _logger;

        public CalypsoAiService(HttpClient httpClient, IConfiguration configuration, ILogger<CalypsoAiService> logger)
        {
            _httpClient = httpClient;
            _calypsoAiEndpoint = configuration["CalypsoAiEndpoint"];
            _logger = logger;
        }

        public async Task<bool> IsPromptSafeAsync(string prompt)
        {
            if (string.IsNullOrEmpty(_calypsoAiEndpoint))
            {
                _logger.LogError("CalypsoAI endpoint is not configured.");
                return false;
            }

            try
            {
                var requestContent = new StringContent(JsonSerializer.Serialize(new { prompt }), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_calypsoAiEndpoint, requestContent);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scanning prompt with CalypsoAI.");
                return false;
            }
        }
    }
}

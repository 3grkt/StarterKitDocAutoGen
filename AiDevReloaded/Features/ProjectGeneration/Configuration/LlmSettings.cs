namespace AiDevReloaded.Features.ProjectGeneration.Configuration;

public class LlmSettings
{
    public string? Provider { get; set; }
    public OllamaSettings? Ollama { get; set; }
    public OpenAISettings? AzureOpenAI { get; set; }
    public OpenAISettings? OpenAI { get; set; }
    public AnthropicSettings? Anthropic { get; set; }
    public DeepSeekSettings? DeepSeek { get; set; }
}

public class OllamaSettings
{
    public required string Model { get; set; }
    public required string Endpoint { get; set; }
}

public class OpenAISettings
{
    public required string Model { get; set; }
    public required string ApiKey { get; set; }
    public string? Endpoint { get; set; } // Required for Azure
}

public class AnthropicSettings
{
    public required string Model { get; set; }
    public required string ApiKey { get; set; }
    public required string Endpoint { get; set; }
}

public class DeepSeekSettings
{
    public required string Model { get; set; }
    public required string Endpoint { get; set; }
}

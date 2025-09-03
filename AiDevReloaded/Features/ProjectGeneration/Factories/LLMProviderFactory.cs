using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using AiDevReloaded.Features.ProjectGeneration.Configuration;
using Microsoft.SemanticKernel;
using System;

namespace AiDevReloaded.Features.ProjectGeneration.Factories;

public class LLMProviderFactory : IKernelFactory
{
    private readonly LlmSettings _llmSettings;

    public LLMProviderFactory(LlmSettings llmSettings)
    {
        _llmSettings = llmSettings;
    }

    public Kernel CreateKernel()
    {
        var kernelBuilder = Kernel.CreateBuilder();

        switch (_llmSettings.Provider?.ToLowerInvariant())
        {
            case "openai":
                if (_llmSettings.OpenAI != null)
                {
                    kernelBuilder.AddOpenAIChatCompletion(_llmSettings.OpenAI.Model, _llmSettings.OpenAI.ApiKey);
                }
                break;
            case "azure_openai":
                 if (_llmSettings.AzureOpenAI != null)
                {
                    kernelBuilder.AddAzureOpenAIChatCompletion(_llmSettings.AzureOpenAI.Model, _llmSettings.AzureOpenAI.Endpoint, _llmSettings.AzureOpenAI.ApiKey);
                }
                break;
            case "ollama":
                if (_llmSettings.Ollama != null)
                {
                     kernelBuilder.AddOpenAIChatCompletion(
                         modelId: _llmSettings.Ollama.Model,
                         apiKey: null,
                         endpoint: new Uri(_llmSettings.Ollama.Endpoint));
                }
                break;
            case "anthropic":
                if (_llmSettings.Anthropic != null)
                {
                     kernelBuilder.AddOpenAIChatCompletion(
                         modelId: _llmSettings.Anthropic.Model,
                         apiKey: _llmSettings.Anthropic.ApiKey,
                         endpoint: new Uri(_llmSettings.Anthropic.Endpoint));
                }
                break;
            case "deepseek":
                if (_llmSettings.DeepSeek != null)
                {
                     kernelBuilder.AddOpenAIChatCompletion(
                         modelId: _llmSettings.DeepSeek.Model,
                         apiKey: "not-required-but-can-be-set",
                         endpoint: new Uri(_llmSettings.DeepSeek.Endpoint));
                }
                break;
            default:
                throw new InvalidOperationException("No valid LLM provider configured or the provider is not supported.");
        }

        return kernelBuilder.Build();
    }
}

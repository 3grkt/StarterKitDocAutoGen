using Microsoft.SemanticKernel;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using AiDevReloaded.Features.ProjectGeneration.Configuration;
using AiDevReloaded.Features.ProjectGeneration.Models;
using AiDevReloaded.Endpoints;
using AiDevReloaded.Features.ProjectGeneration.Abstractions;
using AiDevReloaded.Features.ProjectGeneration.Services;
using AiDevReloaded.Features.ProjectGeneration.Factories;

var builder = WebApplication.CreateBuilder(args);

// --- Configuration Setup ---

// Add naming conventions from naming.json
builder.Configuration.AddJsonFile("naming.json", optional: false, reloadOnChange: true);

// Bind configuration sections to strongly-typed classes
builder.Services.Configure<LlmSettings>(builder.Configuration.GetSection("llm"));
builder.Services.Configure<NamingConventions>(builder.Configuration);

// --- Dependency Injection ---

// Register configuration classes for direct injection
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<LlmSettings>>().Value);
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<NamingConventions>>().Value);

// Register application services
builder.Services.AddScoped<IProjectOrchestrator, ProjectOrchestrator>();
builder.Services.AddScoped<IPlannerAgent, PlannerAgent>();
builder.Services.AddScoped<IGeneratorAgent, GeneratorAgent>();
builder.Services.AddScoped<IProjectWriter, ProjectWriter>();

// Register Semantic Kernel and its factory
builder.Services.AddSingleton<IKernelFactory, LLMProviderFactory>();
builder.Services.AddSingleton(sp => sp.GetRequiredService<IKernelFactory>().CreateKernel());


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- API Endpoint Configuration ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapProjectEndpoints();

app.Run();

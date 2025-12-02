using RBP.AITemplateGenerator.Application.DTOs;
using RBP.AITemplateGenerator.Application.Interfaces;
using RBP.AITemplateGenerator.Application.Orchestration;
using RBP.AITemplateGenerator.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient<ICalypsoAiService, CalypsoAiService>();
builder.Services.AddScoped<IOrchestrator, Orchestrator>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/generate", async (GenerationRequest request, IOrchestrator orchestrator) =>
{
    var zipBytes = await orchestrator.GenerateProjectAsync(request);
    return Results.File(zipBytes, "application/zip", $"{request.ProjectName}.zip");
});

app.Run();

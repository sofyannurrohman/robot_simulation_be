using System;
using System.Net.Http.Headers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WasteRobotOrchestrator.Application.Common.Behaviors;
using WasteRobotOrchestrator.Application.Features.RobotOperations.ProcessImage;
using WasteRobotOrchestrator.Domain.Interfaces.Repositories;
using WasteRobotOrchestrator.Domain.Interfaces.Services;
using WasteRobotOrchestrator.Infrastructure.Configuration;
using WasteRobotOrchestrator.Infrastructure.Data;
using WasteRobotOrchestrator.Infrastructure.Repositories;
using WasteRobotOrchestrator.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add MediatR
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(ProcessImageCommand).Assembly);
});

// Add behaviors
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

// Validate configuration
var fastApiBaseUrl = builder.Configuration["FastApi:BaseUrl"];
if (string.IsNullOrEmpty(fastApiBaseUrl))
{
    throw new InvalidOperationException("FastApi:BaseUrl configuration is missing or empty");
}

var openAiApiKey = builder.Configuration["OpenAI:ApiKey"];
if (string.IsNullOrEmpty(openAiApiKey))
{
    throw new InvalidOperationException("OpenAI:ApiKey configuration is missing or empty");
}

// Configure HTTP clients
builder.Services.AddHttpClient<IImageClassificationService, FastApiImageClassificationService>(client =>
{
    client.BaseAddress = new Uri(fastApiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient<IOpenAIService, OpenAIService>(client =>
{
    client.BaseAddress = new Uri("https://api.openai.com/v1/");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        "Bearer", builder.Configuration["OpenAI:ApiKey"]);
    client.Timeout = TimeSpan.FromSeconds(30);
});
// Register services
builder.Services.AddScoped<IActionSequenceService, OpenAIActionSequenceService>();
builder.Services.AddScoped<IPromptBuilderService, PromptBuilderService>();

// Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<OpenAIOptions>(builder.Configuration.GetSection(OpenAIOptions.SectionName));
// Register repository
builder.Services.AddScoped<IRobotOperationRepository, RobotOperationRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
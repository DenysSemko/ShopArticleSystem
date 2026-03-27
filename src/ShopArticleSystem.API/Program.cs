using System.Text.Json.Serialization;
using ShopArticleSystem.API.Common;
using ShopArticleSystem.API.Extensions;
using ShopArticleSystem.Application.Common;
using ShopArticleSystem.Infrastructure.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services
    .AddApplication()
    .AddInfrastructure()
    .AddPresentation();

// Enforce strict numeric handling globally so quoted numbers don't bind silently
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.MapHealthChecks("api/health");

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.MapEndpoints();

await app.RunAsync();

public partial class Program {}
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SlothSec.RiskCore.Interfaces;
using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Core Risk Engines
builder.Services.AddScoped<ICvssCalculator, CvssCalculator>();
builder.Services.AddScoped<IOwaspRiskEngine, OwaspRiskEngine>();
builder.Services.AddHttpClient<IAbuseIpLookup, AbuseIpLookup>();

// Allow BlazorUI to call WebAPI during local development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.MapControllers();

// 1. Regular OWASP Risk Rating (16 factors + 3x3 Severity Matrix)
app.MapPost("/api/owasp/detailed", (OwaspRiskInput input, IOwaspRiskEngine owasp) =>
{
    var result = owasp.CalculateDetailed(input);
    return Results.Ok(result);
})
.WithName("CalculateOwaspDetailed");

// 2. CVSS v4.0 + OWASP AIVSS v1.0 from structured metrics
app.MapPost("/api/aivss/calculate", (AivssRequest req, ICvssCalculator cvss) =>
{
    const string defaultVector = "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:H/VI:H/VA:N/SC:N/SI:N/SA:N";

    double baseScore = string.IsNullOrWhiteSpace(req.CvssVector)
        ? req.CvssBaseScore
        : cvss.CalculateCvssV4FromVector(req.CvssVector);

    string vector = string.IsNullOrWhiteSpace(req.CvssVector)
        ? defaultVector
        : req.CvssVector;

    var result = cvss.CalculateAivss(baseScore, req.Aivss, vector);
    return Results.Ok(result);
})
.WithName("CalculateAivss");

// 3. CVSS v4.0 + OWASP AIVSS v1.0 from a single combined vector string
app.MapPost("/api/aivss/vector", (VectorRequest req, ICvssCalculator cvss) =>
{
    var result = cvss.CalculateFromCombinedVector(req.CombinedVector);
    return Results.Ok(result);
})
.WithName("CalculateAivssFromVector");

var trainingService = new SlothSec.RiskCore.Services.SecurityTrainingService();

app.MapGet("/api/training/lessons", () => Results.Ok(trainingService.GetAllLessons()))
   .WithName("GetTrainingLessons");

app.MapGet("/api/training/scenarios", () => Results.Ok(trainingService.GetInteractiveScenarios()))
   .WithName("GetTrainingScenarios");

app.Run();

public record AivssRequest(double CvssBaseScore, AivssMetrics Aivss, string? CvssVector = null);
public record VectorRequest(string CombinedVector);

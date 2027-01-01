using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SlothSec.RiskCore.Interfaces;
using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;
using SlothSec.WebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// EF Core SQLite Persistence
builder.Services.AddDbContext<SlothSecDbContext>(opt =>
    opt.UseSqlite("Data Source=slothsec.db"));

// Core Risk Engines & Services
builder.Services.AddScoped<ICvssCalculator, CvssCalculator>();
builder.Services.AddScoped<IOwaspRiskEngine, OwaspRiskEngine>();
builder.Services.AddSingleton<SecurityTrainingService>();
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

// Ensure SQLite database & Assessments table are created on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SlothSecDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

// Protect /api/assessments routes with X-Api-Key header check
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/assessments"))
    {
        var configuredKey = app.Configuration["ApiAuth:ApiKey"];
        if (!context.Request.Headers.TryGetValue("X-Api-Key", out var providedKey) ||
            providedKey != configuredKey)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing or invalid X-Api-Key header." });
            return;
        }
    }
    await next();
});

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

// 4. Security Training & Remediation Guides
app.MapGet("/api/training/lessons", (SecurityTrainingService training) =>
    Results.Ok(training.GetAllLessons()))
   .WithName("GetTrainingLessons");

app.MapGet("/api/training/scenarios", (SecurityTrainingService training) =>
    Results.Ok(training.GetInteractiveScenarios()))
   .WithName("GetTrainingScenarios");

// 5. Persistent Saved Assessments (Protected by X-Api-Key)
app.MapGet("/api/assessments", async (string? ownerEmail, SlothSecDbContext db) =>
{
    var query = db.Assessments.AsQueryable();
    if (!string.IsNullOrWhiteSpace(ownerEmail))
        query = query.Where(a => a.OwnerEmail == ownerEmail);

    var list = await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync();
    return Results.Ok(list);
})
.WithName("GetSavedAssessments");

app.MapPost("/api/assessments", async (SavedAssessment item, SlothSecDbContext db) =>
{
    item.Id = 0;
    item.CreatedAtUtc = DateTime.UtcNow;
    db.Assessments.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/api/assessments/{item.Id}", item);
})
.WithName("CreateSavedAssessment");

app.MapDelete("/api/assessments/{id:int}", async (int id, SlothSecDbContext db) =>
{
    var found = await db.Assessments.FindAsync(id);
    if (found is null) return Results.NotFound();

    db.Assessments.Remove(found);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteSavedAssessment");

app.Run();

public record AivssRequest(double CvssBaseScore, AivssMetrics Aivss, string? CvssVector = null);
public record VectorRequest(string CombinedVector);

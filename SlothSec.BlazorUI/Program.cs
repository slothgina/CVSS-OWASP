using SlothSec.BlazorUI.Components;
using SlothSec.BlazorUI.Services;

var builder = WebApplication.CreateBuilder(args);

// Modern .NET 10 Blazor Web App services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUri = new Uri("http://localhost:5214/");

builder.Services.AddHttpClient<AbuseApiClient>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<CvssApiService>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<OwaspApiService>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddSingleton<SlothSec.RiskCore.Services.SecurityTrainingService>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

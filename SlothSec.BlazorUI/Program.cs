using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using SlothSec.BlazorUI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var apiBaseUri = new Uri("http://localhost:5214/");

builder.Services.AddHttpClient<AbuseApiClient>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<CvssApiService>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<OwaspApiService>(client => client.BaseAddress = apiBaseUri);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

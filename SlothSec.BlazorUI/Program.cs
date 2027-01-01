using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SlothSec.BlazorUI.Components;
using SlothSec.BlazorUI.Data;
using SlothSec.BlazorUI.Services;

var builder = WebApplication.CreateBuilder(args);

// Modern .NET 10 Blazor Web App services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Identity + SQLite Auth Store
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseSqlite("Data Source=slothsec-auth.db"));

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddAuthorizationBuilder();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

var apiBaseUri = new Uri("http://localhost:5214/");

builder.Services.AddHttpClient<AbuseApiClient>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<CvssApiService>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<OwaspApiService>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddHttpClient<AssessmentHistoryService>(client => client.BaseAddress = apiBaseUri);
builder.Services.AddSingleton<SlothSec.RiskCore.Services.SecurityTrainingService>();

var app = builder.Build();

// Auto-create Identity SQLite database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Cookie-based Auth Endpoints for Login.razor & NavMenu
app.MapPost("/auth/login", async (
    [FromForm] string email,
    [FromForm] string password,
    SignInManager<IdentityUser> signInManager) =>
{
    var result = await signInManager.PasswordSignInAsync(email, password, isPersistent: true, lockoutOnFailure: false);
    return result.Succeeded
        ? Results.Redirect("/history")
        : Results.Redirect("/login?error=" + Uri.EscapeDataString("Invalid email or password."));
}).DisableAntiforgery();

app.MapPost("/auth/register", async (
    [FromForm] string email,
    [FromForm] string password,
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager) =>
{
    var user = new IdentityUser { UserName = email, Email = email };
    var createResult = await userManager.CreateAsync(user, password);
    if (!createResult.Succeeded)
    {
        var msg = string.Join(" ", createResult.Errors.Select(e => e.Description));
        return Results.Redirect("/login?error=" + Uri.EscapeDataString(msg));
    }

    await signInManager.SignInAsync(user, isPersistent: true);
    return Results.Redirect("/history");
}).DisableAntiforgery();

app.MapPost("/auth/logout", async (SignInManager<IdentityUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/");
}).DisableAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();


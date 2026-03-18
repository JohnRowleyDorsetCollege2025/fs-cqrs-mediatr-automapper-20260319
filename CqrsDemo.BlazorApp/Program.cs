using CqrsDemo.BlazorApp.Components;
using CqrsDemo.BlazorApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Blazor with Interactive Server rendering ─────────────────────────────────
// AddInteractiveServerComponents enables the SignalR-backed render mode.
// Pages decorated with @rendermode InteractiveServer will have full C# interactivity.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ── Typed HttpClient for the Products API ────────────────────────────────────
// The base address is read from appsettings.json so it's easy to change
// between environments without recompiling.
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                 ?? "https://localhost:7245";

builder.Services.AddHttpClient<ProductApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

var app = builder.Build();

// ── Middleware Pipeline ──────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

using System.Reflection;
using CqrsDemo.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── MVC Controllers ─────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── Swagger / OpenAPI ───────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "CqrsDemo API",
        Version = "v1",
        Description = "Tutorial API demonstrating CQRS with MediatR, AutoMapper and EF Core (in-memory)."
    });
});

// ── EF Core — In-Memory Database ───────────────────────────────────────────
// UseInMemoryDatabase requires the Microsoft.EntityFrameworkCore.InMemory package.
// Data is lost when the process restarts — perfect for demos and tests.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("CqrsDemoDB"));

// ── MediatR ─────────────────────────────────────────────────────────────────
// RegisterServicesFromAssembly scans the assembly for all IRequestHandler<,>
// implementations and wires them up automatically — no manual registration.
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

// ── AutoMapper ──────────────────────────────────────────────────────────────
// AddAutoMapper scans the assembly for all Profile subclasses and registers them.
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

// ── In-Memory Caching ───────────────────────────────────────────────────────
// IMemoryCache is built into ASP.NET Core — no extra package needed.
builder.Services.AddMemoryCache();

// ── CORS ────────────────────────────────────────────────────────────────────
// Allow the Blazor Server app to call this API during development.
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
        policy.WithOrigins(
                builder.Configuration["AllowedOrigins"] ?? "https://localhost:7002",
                "http://localhost:5002")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ── Seed Data ───────────────────────────────────────────────────────────────
// Resolve the DbContext from DI and seed sample products.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

// ── Middleware Pipeline ──────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CqrsDemo API v1");
        options.RoutePrefix = string.Empty; // Swagger UI at the root URL
    });
}

app.UseHttpsRedirection();
app.UseCors("BlazorPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();

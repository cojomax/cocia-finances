using Cocia.Api;
using Cocia.Api.Features.Institutions;
using Cocia.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = AppHost.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInstitutions();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>(name: "postgres", tags: ["ready"]);

var app = builder.Build();

app.MapInstitutions();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapGet("/", () => "Hello World!");

app.Run();

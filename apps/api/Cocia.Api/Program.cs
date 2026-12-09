using Cocia.Api;
using Cocia.Api.Development;
using Cocia.Api.Features.Institutions;
using Cocia.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;

var builder = AppHost.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    // Slice types are nested (<Feature>.Response); prefix the declaring type so
    // schema names are unique and readable in the client (<Feature>Response).
    options.CreateSchemaReferenceId = type =>
        type.Type.DeclaringType is { } outer
            ? $"{outer.Name}{type.Type.Name}"
            : OpenApiOptions.CreateDefaultSchemaReferenceId(type);
});
builder.Services.AddInstitutions();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>(name: "postgres", tags: ["ready"]);

var app = builder.Build();

if (args.FirstOrDefault() == "seed")
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("Seeding is only allowed in Development.");
    }

    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await db.Database.MigrateAsync();
    int inserted = await Seeder.SeedAsync(db, CancellationToken.None);

    if (inserted > 0)
    {
        app.Logger.Seeded(inserted);
    }
    else
    {
        app.Logger.SeedSkipped();
    }

    return;
}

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

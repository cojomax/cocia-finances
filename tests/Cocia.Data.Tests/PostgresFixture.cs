using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Testcontainers.PostgreSql;

namespace Cocia.Data.Tests;

/// <summary>
/// One throwaway Postgres container per test class, migrated to the latest schema.
/// Contexts are resolved through <see cref="DataServiceCollectionExtensions.AddCociaData"/>,
/// so tests exercise the same wiring as the API and worker.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18.7").Build();
    private readonly List<IAsyncDisposable> _disposables = [];

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await using var db = CreateContext(new FakeTimeProvider());
        await db.Database.MigrateAsync();
    }

    public async ValueTask DisposeAsync()
    {
        // Reverse order: scopes before the providers that own them.
        for (int i = _disposables.Count - 1; i >= 0; i--)
        {
            await _disposables[i].DisposeAsync();
        }

        await _container.DisposeAsync();
    }

    public AppDbContext CreateContext(TimeProvider time)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = _container.GetConnectionString(),
            })
            .Build();

        var services = new ServiceCollection()
            .AddSingleton(configuration)
            // Register the clock before AddCociaData, which uses TryAddSingleton for TimeProvider.
            .AddSingleton(time)
            .AddCociaData()
            .BuildServiceProvider(validateScopes: true);

        var scope = services.CreateAsyncScope();

        _disposables.Add(services);
        _disposables.Add(scope);

        return scope.ServiceProvider.GetRequiredService<AppDbContext>();
    }
}

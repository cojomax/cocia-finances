using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Testcontainers.PostgreSql;

namespace Cocia.Data.Tests;

/// <summary>
/// One throwaway Postgres container per test class, migrated to the latest schema.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18.7").Build();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await using AppDbContext db = CreateContext(new FakeTimeProvider());
        await db.Database.MigrateAsync();
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();

    public AppDbContext CreateContext(TimeProvider time)
    {
        DbContextOptions options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(new AuditTimestampsInterceptor(time))
            .Options;

        return new AppDbContext(options);
    }
}

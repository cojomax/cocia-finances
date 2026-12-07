using Cocia.Domain.Institutions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace Cocia.Data.Tests;

public sealed class AuditTimestampsInterceptorTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    // Whole microseconds: Postgres timestamptz stores microsecond precision.
    private static readonly DateTimeOffset Start = new(2026, 3, 1, 8, 30, 0, TimeSpan.Zero);

    private readonly FakeTimeProvider _time = new(Start);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AddingAnEntitySetsCreatedAtAndUpdatedAtToNow()
    {
        Institution institution = Institution.Create("Acme Bank", "ZA");

        await using (AppDbContext db = postgres.CreateContext(_time))
        {
            db.Institutions.Add(institution);
            await db.SaveChangesAsync(Ct);
        }

        Institution saved = await Reload(institution.Id);
        Assert.Equal(Start, saved.CreatedAt);
        Assert.Equal(Start, saved.UpdatedAt);
    }

    [Fact]
    public async Task ModifyingAnEntityAdvancesUpdatedAtAndKeepsCreatedAt()
    {
        Institution institution = Institution.Create("Harbour Savings", "HK");

        await using (AppDbContext db = postgres.CreateContext(_time))
        {
            db.Institutions.Add(institution);
            await db.SaveChangesAsync(Ct);
        }

        _time.Advance(TimeSpan.FromHours(2));

        await using (AppDbContext db = postgres.CreateContext(_time))
        {
            Institution tracked = await db.Institutions.SingleAsync(i => i.Id == institution.Id, Ct);
            tracked.Rename("Harbour Savings Bank");
            await db.SaveChangesAsync(Ct);
        }

        Institution saved = await Reload(institution.Id);
        Assert.Equal(Start, saved.CreatedAt);
        Assert.Equal(Start.AddHours(2), saved.UpdatedAt);
    }

    [Fact]
    public async Task SavingWithoutChangesLeavesTimestampsUntouched()
    {
        Institution institution = Institution.Create("Example Brokerage", "US");

        await using (AppDbContext db = postgres.CreateContext(_time))
        {
            db.Institutions.Add(institution);
            await db.SaveChangesAsync(Ct);
        }

        _time.Advance(TimeSpan.FromHours(2));

        await using (AppDbContext db = postgres.CreateContext(_time))
        {
            _ = await db.Institutions.SingleAsync(i => i.Id == institution.Id, Ct);
            await db.SaveChangesAsync(Ct);
        }

        Institution saved = await Reload(institution.Id);
        Assert.Equal(Start, saved.CreatedAt);
        Assert.Equal(Start, saved.UpdatedAt);
    }

    private async Task<Institution> Reload(Guid id)
    {
        await using AppDbContext db = postgres.CreateContext(_time);
        return await db.Institutions.AsNoTracking().SingleAsync(i => i.Id == id, Ct);
    }
}

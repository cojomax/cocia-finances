using Cocia.Data;
using Cocia.Domain.Institutions;
using Microsoft.EntityFrameworkCore;

namespace Cocia.Api.Development;

// TODO move to Cocia.TestData (Phase 3)
public static class Seeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.Institutions.AnyAsync(ct))
        {
            return; // Idempotent; already seeded
        }

        db.Institutions.AddRange(
            Institution.Create("Acme Bank", "ZA"),
            Institution.Create("Harbour Savings", "HK"),
            Institution.Create("Example Brokerage", "US"));

        await db.SaveChangesAsync(ct);
    }
}

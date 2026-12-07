using Cocia.Data;
using Cocia.Domain.Institutions;
using Microsoft.EntityFrameworkCore;

namespace Cocia.Api.Development;

// TODO move to Cocia.TestData (Phase 3)
public static class Seeder
{
    /// <summary>
    /// Inserts synthetic institutions into an empty database.
    /// </summary>
    /// <returns>
    /// The number of institutions inserted; 0 if any already existed.
    /// </returns>
    public static async Task<int> SeedAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.Institutions.AnyAsync(ct))
        {
            return 0; // Idempotent; already seeded
        }

        Institution[] institutions =
        [
            Institution.Create("Acme Bank", "ZA"),
            Institution.Create("Harbour Savings", "HK"),
            Institution.Create("Example Brokerage", "US"),
        ];

        db.Institutions.AddRange(institutions);
        await db.SaveChangesAsync(ct);

        return institutions.Length;
    }
}

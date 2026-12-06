using Cocia.Data;
using Microsoft.EntityFrameworkCore;

namespace Cocia.Api.Features.Institutions;

public static class ListInstitutions
{
    public sealed record Query;

    public sealed record Response(Guid Id, string Name, string Country);

    internal sealed class Handler(AppDbContext db)
    {
        public async Task<IReadOnlyList<Response>> Handle(Query query, CancellationToken ct) =>
            await db.Institutions
                .AsNoTracking()
                .OrderBy(i => i.Name).ThenBy(i => i.Country)
                .Select(i => new Response(i.Id, i.Name, i.Country))
                .ToListAsync(ct);
    }

    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", async (Handler handler, CancellationToken ct) =>
                TypedResults.Ok(await handler.Handle(new Query(), ct)))
            .WithName("ListInstitutions")
            .WithSummary("Lists all institutions");
}

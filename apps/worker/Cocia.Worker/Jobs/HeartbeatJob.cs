using Cocia.Data;
using Microsoft.EntityFrameworkCore;

namespace Cocia.Worker.Jobs;

/// <summary>
/// Proves the worker's wiring end to end: config → DI → Postgres → logs. Replaced by real jobs in Phase 3.
/// </summary>
public sealed partial class HeartbeatJob(AppDbContext db, ILogger<HeartbeatJob> logger)
{
    public async Task RunAsync(CancellationToken ct)
    {
        int institutions = await db.Institutions.CountAsync(ct);
        LogHeartbeat(logger, institutions);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Heartbeat: database reachable, {Institutions} institutions")]
    private static partial void LogHeartbeat(ILogger logger, int institutions);
}

namespace Cocia.Api.Development;

internal static partial class SeederLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Seeded {Count} institutions.")]
    public static partial void Seeded(this ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Information, Message = "Skipped seeding: the database already has institutions.")]
    public static partial void SeedSkipped(this ILogger logger);
}

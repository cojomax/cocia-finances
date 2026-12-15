using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cocia.Data;

public static class DataServiceCollectionExtensions
{
    public static IServiceCollection AddCociaData(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<AuditTimestampsInterceptor>();
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            string connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("Default")
                                      ?? throw new InvalidOperationException(
                                          "Connection string 'Default' is not configured.");
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(sp.GetRequiredService<AuditTimestampsInterceptor>());
        });

        return services;
    }
}

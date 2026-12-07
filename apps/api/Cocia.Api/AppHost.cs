using Cocia.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cocia.Api;

public static class AppHost
{
    public static WebApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<AuditTimestampsInterceptor>();

        builder.Services.AddDbContext<AppDbContext>((services, options) =>
            ConfigureDbContext(options, builder.Configuration, services));

        return builder;
    }

    private static void ConfigureDbContext(
        DbContextOptionsBuilder options,
        IConfiguration configuration,
        IServiceProvider services)
    {
        string connectionString = configuration.GetConnectionString("Default")
                                  ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(services.GetRequiredService<AuditTimestampsInterceptor>());
    }
}

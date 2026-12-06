using Cocia.Data;
using Microsoft.EntityFrameworkCore;

namespace Cocia.Api;

public static class AppHost
{
    public static WebApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(options => 
            ConfigureDbContext(options, builder.Configuration));

        return builder;
    }
    
    private static void ConfigureDbContext(DbContextOptionsBuilder options, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Default")
                                  ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();
    }
}

using Cocia.Data;

namespace Cocia.Api;

public static class AppHost
{
    public static WebApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCociaData();

        return builder;
    }
}

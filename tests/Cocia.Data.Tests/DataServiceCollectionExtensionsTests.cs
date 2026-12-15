using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cocia.Data.Tests;

public sealed class DataServiceCollectionExtensionsTests
{
    [Fact]
    public void ResolvingTheContextWithoutADefaultConnectionStringThrows()
    {
        using var services = new ServiceCollection()
            .AddSingleton<IConfiguration>(new ConfigurationBuilder().Build())
            .AddCociaData()
            .BuildServiceProvider(validateScopes: true);

        using var scope = services.CreateScope();

        var ex =
            Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<AppDbContext>());

        Assert.Contains("'Default'", ex.Message);
    }
}

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Cocia.Bff.Tests;

/// <summary>
/// Hosts the BFF in memory, pointed at <paramref name="apiAddress"/> (null leaves it unset), serving the SPA from a temporary web root.
/// </summary>
public sealed class BffFactory(Uri? apiAddress) : WebApplicationFactory<Program>
{
    public const string IndexHtml = "<!doctype html><title>Cocia test SPA</title>";

    private readonly string _webRoot = CreateWebRoot();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseWebRoot(_webRoot);
        builder.UseSetting("ReverseProxy:Clusters:api:Destinations:default:Address", apiAddress?.ToString() ?? string.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(_webRoot))
        {
            Directory.Delete(_webRoot, recursive: true);
        }
    }

    private static string CreateWebRoot()
    {
        string root = Path.Combine(Path.GetTempPath(), $"cocia-bff-tests-{Guid.CreateVersion7()}");
        Directory.CreateDirectory(Path.Combine(root, "assets"));
        File.WriteAllText(Path.Combine(root, "index.html"), IndexHtml);
        File.WriteAllText(Path.Combine(root, "assets", "app.js"), "console.log('app');");
        return root;
    }
}

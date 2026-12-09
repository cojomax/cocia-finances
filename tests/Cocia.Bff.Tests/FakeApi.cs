using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Cocia.Bff.Tests;

/// <summary>
/// A stand-in for Cocia.Api on a real loopback port, so the BFF's proxy makes genuine HTTP calls.
/// Every endpoint echoes what it received, so tests can check what the BFF forwarded.
/// </summary>
public sealed class FakeApi : IAsyncLifetime
{
    private WebApplication? _app;

    public Uri BaseAddress { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseKestrel(options => options.Listen(System.Net.IPAddress.Loopback, 0));

        _app = builder.Build();

        _app.MapGet("/institutions", (HttpRequest request) => Results.Json(new
        {
            path = request.Path.Value,
            query = request.QueryString.Value,
        }));

        _app.MapPost("/echo", async (HttpRequest request) =>
        {
            using var reader = new StreamReader(request.Body);
            string body = await reader.ReadToEndAsync();
            return Results.Text(body, request.ContentType, statusCode: StatusCodes.Status201Created);
        });

        _app.MapGet("/boom", () => Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable));

        await _app.StartAsync();

        string address = _app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!
            .Addresses.Single();
        BaseAddress = new Uri(address);
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}

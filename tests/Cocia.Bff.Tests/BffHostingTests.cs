using System.Net;
using System.Net.Sockets;

namespace Cocia.Bff.Tests;

public sealed class BffHostingTests : IDisposable
{
    // A loopback port that is bound but never listening: it stays reserved for this class
    // (no parallel test can be given it), and every proxied call to it is refused immediately.
    private readonly Socket _unreachableApi = BindWithoutListening();
    private readonly BffFactory _factory;

    public BffHostingTests()
    {
        int port = ((IPEndPoint)_unreachableApi.LocalEndPoint!).Port;
        _factory = new BffFactory(new Uri($"http://127.0.0.1:{port}"));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/transactions/0190a1b2-0000-7000-8000-000000000000")]
    public async Task ClientSideRoutesFallBackToIndexHtml(string path)
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            BffFactory.IndexHtml,
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/index.html")]
    [InlineData("/transactions")]
    public async Task IndexHtmlIsNeverCachedWithoutRevalidation(string path)
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoCache, $"Expected no-cache on {path}");
    }

    [Fact]
    public async Task StaticAssetsAreServedFromTheWebRootAndCachedImmutably()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri("/assets/app.js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            "console.log('app');",
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Contains("immutable", response.Headers.CacheControl?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task FallbackDoesNotAnswerNonGetRequests()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.PostAsync(
            new Uri("/transactions", UriKind.Relative), content: null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task UnreachableApiReturns502()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri("/api/institutions", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }

    [Fact]
    public async Task LivenessEndpointDoesNotDependOnTheApi()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri("/health/live", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public void StartupFailsWhenTheApiAddressIsNotConfigured()
    {
        using var factory = new BffFactory(apiAddress: null);

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("No address found for destination", exception.ToString(), StringComparison.Ordinal);
    }

    public void Dispose()
    {
        _factory.Dispose();
        _unreachableApi.Dispose();
    }

    private static Socket BindWithoutListening()
    {
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        return socket;
    }
}

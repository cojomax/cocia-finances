using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Cocia.Bff.Tests;

public sealed class ApiProxyTests(FakeApi api) : IClassFixture<FakeApi>, IDisposable
{
    private readonly BffFactory _factory = new(api.BaseAddress);

    private sealed record EchoedRequest(string Path, string Query);

    [Fact]
    public async Task GetUnderApiIsForwardedWithoutThePrefixAndKeepsTheQuery()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri("/api/institutions?page=2&size=10", UriKind.Relative),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        EchoedRequest? echoed = await response.Content.ReadFromJsonAsync<EchoedRequest>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(echoed);
        Assert.Equal("/institutions", echoed.Path);
        Assert.Equal("?page=2&size=10", echoed.Query);
    }

    [Fact]
    public async Task PostBodyContentTypeAndStatusPassThrough()
    {
        HttpClient client = _factory.CreateClient();
        using var content = new StringContent("""{"name":"Synthetic Bank"}""", Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync(
            new Uri("/api/echo", UriKind.Relative), content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            """{"name":"Synthetic Bank"}""",
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UpstreamErrorStatusPassesThrough()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri("/api/boom", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task UnknownApiPathReturnsTheUpstream404NotTheSpa()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            new Uri("/api/does-not-exist", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.DoesNotContain(BffFactory.IndexHtml, body, StringComparison.Ordinal);
    }

    public void Dispose() => _factory.Dispose();
}

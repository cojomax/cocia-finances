using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// /api/* is forwarded to Cocia.Api with the prefix stripped (ADR-0002, ADR-0011).
// Routes and the API's address live in the "ReverseProxy" configuration section.
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHealthChecks();

var app = builder.Build();

// The React build (wwwroot). index.html must always be revalidated, or a browser keeps
// an old copy pointing at hashed assets a new deployment no longer has. Vite fingerprints
// everything under /assets, so those can be cached forever.
var spaFiles = new StaticFileOptions { OnPrepareResponse = SetSpaCacheHeaders };

app.UseDefaultFiles();
app.UseStaticFiles(spaFiles);

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapReverseProxy();

// Client-side routes get index.html. Fallback endpoints have the lowest route priority,
// so /api/* is always proxied and unknown API paths get the API's own 404.
app.MapFallbackToFile("index.html", spaFiles);

app.Run();

static void SetSpaCacheHeaders(StaticFileResponseContext context)
{
    var headers = context.Context.Response.GetTypedHeaders();

    headers.CacheControl = context.Context.Request.Path.StartsWithSegments("/assets", StringComparison.Ordinal)
        ? new CacheControlHeaderValue { Public = true, MaxAge = TimeSpan.FromDays(365), Extensions = { new NameValueHeaderValue("immutable") } }
        : new CacheControlHeaderValue { NoCache = true };
}

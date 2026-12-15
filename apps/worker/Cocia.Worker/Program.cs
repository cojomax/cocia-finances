using Cocia.Data;
using Cocia.Worker.Jobs;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddCociaData();
builder.Services.AddScoped<HeartbeatJob>();

using var host = builder.Build();
await host.StartAsync();   // wires Ctrl+C / SIGTERM to ApplicationStopping

var stopping = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;
string jobName = args.FirstOrDefault() ?? "heartbeat";
int exitCode = 0;

try
{
    await using var scope = host.Services.CreateAsyncScope();
    switch (jobName)
    {
        case "heartbeat":
            await scope.ServiceProvider.GetRequiredService<HeartbeatJob>().RunAsync(stopping);
            break;
        default:
            throw new ArgumentException($"Unknown job '{jobName}'.");
    }
}
catch (Exception ex) when (ex is not OperationCanceledException)
{
    host.Services.GetRequiredService<ILogger<Program>>().LogJobFailed(jobName, ex);
    exitCode = 1;
}

await host.StopAsync();
return exitCode;

internal static partial class Log
{
    [LoggerMessage(Level = LogLevel.Error, Message = "Job {Job} failed")]
    public static partial void LogJobFailed(this ILogger logger, string job, Exception ex);
}

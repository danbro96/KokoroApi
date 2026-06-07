using KokoroApi.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace KokoroApi.Endpoints;

/// <summary>
/// Liveness (<c>/livez</c>) and readiness (<c>/readyz</c>) probes built on the ASP.NET Core
/// health-check framework. Liveness reports process-up only; readiness reports whether the
/// Kokoro model has finished loading. Names follow the k8s "z-pages" convention; <c>/healthz</c>
/// is deliberately avoided as ambiguous.
/// </summary>
public static class HealthChecks
{
    private const string LiveTag = "live";
    private const string ReadyTag = "ready";

    public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            // Liveness: the process is up and serving. Touches no dependencies, so a failure
            // here means "restart me", never "the model is still loading".
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: [LiveTag])
            // Readiness: the Kokoro model has finished loading. In-memory flag, so no timeout.
            .AddCheck<ModelHealthCheck>(
                "model",
                failureStatus: HealthStatus.Unhealthy,
                tags: [ReadyTag]);
        return services;
    }

    public static void MapAppHealthChecks(this IEndpointRouteBuilder app, IHostEnvironment env)
    {
        // Detailed per-dependency JSON only outside Production — the body reveals internal
        // state and these probes are anonymous. Production falls back to the framework's
        // minimal plaintext status.
        var detailed = !env.IsProduction();

        app.MapHealthChecks("/livez", Options(LiveTag, detailed))
            .AllowAnonymous()
            .DisableHttpMetrics();

        app.MapHealthChecks("/readyz", Options(ReadyTag, detailed))
            .AllowAnonymous()
            .DisableHttpMetrics();
    }

    private static HealthCheckOptions Options(string tag, bool detailed)
    {
        var options = new HealthCheckOptions { Predicate = check => check.Tags.Contains(tag) };
        // Leaving ResponseWriter unset keeps the framework default (minimal plaintext status).
        if (detailed) options.ResponseWriter = WriteJsonReport;
        return options;
    }

    private static Task WriteJsonReport(HttpContext context, HealthReport report) =>
        context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString(),
            totalDurationMs = report.TotalDuration.TotalMilliseconds,
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                durationMs = e.Value.Duration.TotalMilliseconds,
                description = e.Value.Description,
                error = e.Value.Exception?.Message,
            }),
        });
}

/// <summary>
/// Readiness check: the Kokoro TTS model has finished loading into the singleton synthesizer.
/// Non-blocking — reads the synthesizer's ready flag rather than awaiting the load task.
/// </summary>
internal sealed class ModelHealthCheck(IKokoroSynthesizer synth) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(synth.IsReady
            ? HealthCheckResult.Healthy("Model loaded.")
            : HealthCheckResult.Unhealthy("Model still loading."));
}

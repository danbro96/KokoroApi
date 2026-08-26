using KokoroApi.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace KokoroApi.Endpoints;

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

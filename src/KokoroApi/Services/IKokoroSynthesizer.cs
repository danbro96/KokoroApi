using KokoroApi.Models;

namespace KokoroApi.Services;

public interface IKokoroSynthesizer
{
    /// <summary>
    /// True once the model has finished loading. Non-blocking — for the <c>/readyz</c> probe,
    /// unlike <see cref="WaitReadyAsync"/> which awaits the load.
    /// </summary>
    bool IsReady { get; }

    Task<bool> WaitReadyAsync(CancellationToken ct);

    Task<byte[]> SynthesizeWavAsync(string text, string? voice, float? speed, CancellationToken ct);

    Task<float[]> SynthesizeSegmentAsync(string segment, string? voice, float? speed, CancellationToken ct);

    IReadOnlyList<VoiceInfo> GetVoices();
}

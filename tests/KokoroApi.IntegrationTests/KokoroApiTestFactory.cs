using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace KokoroApi.IntegrationTests;

/// <summary>
/// Hosts the real app in-process. The TTS model loader (the <c>KokoroSynthesizer</c> hosted service) is removed so
/// the host boots instantly without downloading the ~320 MB model — the smoke tests assert only boot, OpenAPI, and
/// the API-key auth gate, none of which touch the synthesizer.
/// </summary>
public sealed class KokoroApiTestFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureTestServices(services => services.RemoveAll<IHostedService>());
    }
}

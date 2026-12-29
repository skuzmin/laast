using System;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("macos")]
public class MacInputHookServiceService(ILogger logger) : IInputHookService
{
#pragma warning disable CS0067
    public event Action<string>? Logged;
#pragma warning restore CS0067

    public void Dispose()
    {
        logger.LogError("Mac input hook is not implemented");
    }

    public void Start()
    {
        logger.LogError("Mac input hook is not implemented");
    }

    public void Stop()
    {
        logger.LogError("Mac input hook is not implemented");
    }
}
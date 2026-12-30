using System;
using System.Runtime.Versioning;
using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("macos")]
public class MacInputHookServiceService(ILogger logger) : IInputHookService
{
#pragma warning disable CS0067
    public event Action<InputEvent>? Intercept;
#pragma warning restore CS0067

    public void Dispose()
    {
        logger.LogError("Dispose: Mac input hook is not implemented");
    }


    public void Start(bool keyboard, bool mouse)
    {
        logger.LogError("Start: Mac input hook is not implemented");
    }

    public void Stop()
    {
        logger.LogError("Stop: Mac input hook is not implemented");
    }
}
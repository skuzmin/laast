using System;
using Laast.Client.Models;

namespace Laast.Client.Services;

public interface IBridgeService : IDisposable
{
    bool IsStarted { get; }
    BridgeConfiguration Configuration { get; }
    void SaveConfiguration(BridgeConfiguration configuration);
    void Start();
    void Stop();
}
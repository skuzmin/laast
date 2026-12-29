using System;
using Laast.Client.Models;

namespace Laast.Client.Services;

public interface IBridgeService : IDisposable
{
    BridgeConfiguration Configuration { get; }
    void SaveConfiguration(BridgeConfiguration configuration);
}
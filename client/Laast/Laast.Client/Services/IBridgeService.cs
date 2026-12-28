using Laast.Client.Models;

namespace Laast.Client.Services;

public interface IBridgeService
{
    BridgeConfiguration Configuration { get; }
    void SaveConfiguration(BridgeConfiguration configuration);
}
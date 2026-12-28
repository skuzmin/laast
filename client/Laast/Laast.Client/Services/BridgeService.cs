using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class BridgeService(IAppConfigService appConfigService, ILogger logger) : IBridgeService
{
    public BridgeConfiguration Configuration => appConfigService.Configuration.BridgeConfiguration;

    public void SaveConfiguration(BridgeConfiguration configuration)
    {
        appConfigService.Configuration.BridgeConfiguration = configuration;
        appConfigService.SaveConfig();
        logger.LogInformation("Bridge configuration has been saved");
    }
}
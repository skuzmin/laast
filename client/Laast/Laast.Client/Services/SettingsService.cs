using System.Collections.Generic;
using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class SettingsService : ISettingsService
{
    private readonly IAppConfigService _appConfigService;
    private readonly ILogger _logger;
    public SettingsConfiguration Configuration => _appConfigService.Configuration.SettingsConfiguration;

    public IReadOnlyList<string> DebugLevels { get; } =
        [Constants.DebugLevel.None, Constants.DebugLevel.Default, Constants.DebugLevel.Detailed];

    public IReadOnlyList<string> MinimizeModes { get; } =
        [Constants.MinimizeModes.Default, Constants.MinimizeModes.Compact];

    public SettingsService(IAppConfigService appConfigService, ILogger logger)
    {
        _appConfigService = appConfigService;
        _logger = logger;
    }

    public void ApplySettings()
    {
        SetDebugLevel(Configuration.GeneralConfiguration.DebugLevel);
        _logger.LogInformation("Settings applied");
    }

    public void SaveConfiguration(SettingsConfiguration configuration)
    {
        _appConfigService.Configuration.SettingsConfiguration = configuration;
        _appConfigService.SaveConfig();
        SetDebugLevel(configuration.GeneralConfiguration.DebugLevel);
        _logger.LogInformation("Settings configuration has been saved");
    }

    private void SetDebugLevel(string debugLevel)
    {
        var logger = (_logger as AppLogger)!;
        switch (debugLevel)
        {
            case Constants.DebugLevel.Default:
                logger.SetDebugLevel(LogLevel.Warning);
                break;
            case Constants.DebugLevel.Detailed:
                logger.SetDebugLevel(LogLevel.Trace);
                break;
            default:
                logger.SetDebugLevel(LogLevel.None);
                break;
        }
    }
}
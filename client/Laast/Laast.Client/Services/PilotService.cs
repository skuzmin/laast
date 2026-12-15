using System.Collections.Generic;
using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class PilotService : IPilotService
{
    private readonly IAppConfigService _appConfigService;
    private readonly ILogger _logger;
    public IReadOnlyList<PilotConfiguration> Configurations => _appConfigService.Configuration.PilotConfigurations;
    public PilotConfiguration? SelectedConfiguration { get; private set; }

    public PilotService(IAppConfigService appConfigService, ILogger logger)
    {
        _appConfigService = appConfigService;
        _logger = logger;
    }

    public void SaveConfiguration(PilotConfiguration configuration)
    {
        var index = _appConfigService.Configuration.PilotConfigurations.FindIndex(c => c.Id == configuration.Id);
        if (index == -1)
        {
            _appConfigService.Configuration.PilotConfigurations.Add(configuration);
        }
        else
        {
            _appConfigService.Configuration.PilotConfigurations[index] = configuration;
        }

        _appConfigService.SaveConfig();
        _logger.LogInformation("Pilot configuration has been saved");
    }

    public void SelectConfiguration(PilotConfiguration configuration)
    {
        SelectedConfiguration = configuration;
        _logger.LogInformation("Selected pilot configuration: {Config}", configuration.Name);
    }

    public void DeleteConfiguration(PilotConfiguration configuration)
    {
        if (SelectedConfiguration?.Id == configuration.Id)
        {
            SelectedConfiguration = null;
        }

        _appConfigService.Configuration.PilotConfigurations.Remove(configuration);
        _appConfigService.SaveConfig();
        _logger.LogInformation("Pilot configuration {Config} has been deleted", configuration.Name);
    }
}
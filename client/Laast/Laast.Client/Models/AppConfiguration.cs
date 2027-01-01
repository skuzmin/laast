using System.Collections.Generic;

namespace Laast.Client.Models;

public class AppConfiguration
{
    public List<PilotConfiguration> PilotConfigurations { get; init; } = [];
    public BridgeConfiguration BridgeConfiguration { get; set; } = new();
    public SettingsConfiguration SettingsConfiguration { get; set; } = new();
    public WindowConfiguration WindowConfiguration { get; set; } = new();
}
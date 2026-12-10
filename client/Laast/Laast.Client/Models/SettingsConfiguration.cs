namespace Laast.Client.Models;

public class SettingsConfiguration
{
    public SettingsGeneralConfiguration GeneralConfiguration { get; set; } = new();
    public SettingsHotkeysConfiguration HotkeysConfiguration { get; set; } = new();
}

public class SettingsGeneralConfiguration
{
    public string Locale { get; set; } = "en_GB";
    public string Theme { get; set; } = "Dark";
    public string DebugLevel { get; set; } = Constants.DebugLevel.Default;
}

public class SettingsHotkeysConfiguration {};
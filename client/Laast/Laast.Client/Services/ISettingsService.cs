using System.Collections.Generic;
using Laast.Client.Models;

namespace Laast.Client.Services;

public interface ISettingsService
{
    IReadOnlyList<string> DebugLevels { get; }
    SettingsConfiguration Configuration { get; }
    void SaveConfiguration(SettingsConfiguration configuration);
    void ApplySettings();
}
using System.Collections.Generic;
using Avalonia.Controls;
using Laast.Client.Models;

namespace Laast.Client.Services;

public interface ISettingsService
{
    IReadOnlyList<string> DebugLevels { get; }
    IReadOnlyList<string> MinimizeModes { get; }
    SettingsConfiguration Configuration { get; }
    void SaveConfiguration(SettingsConfiguration configuration);
    void ApplySettings();
}
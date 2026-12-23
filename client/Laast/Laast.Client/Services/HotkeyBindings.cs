using System;
using Avalonia.Controls;
using Laast.Client.Enums;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public sealed class HotkeyBindings(IHotkeyService hotkey, ILogger logger) : IHotkeyBinding
{
    public void Attach(Window window)
    {
        const HotkeyModifiers mods = HotkeyModifiers.Control | HotkeyModifiers.Alt;

        void Add(uint key, Action action)
        {
            hotkey.Register(window, mods, key, action);
        }

        Add(Constants.Hotkeys.KeyF1, () => logger.LogInformation("HOT KEY FOR PILOT"));
        Add(Constants.Hotkeys.KeyF2, () => logger.LogInformation("HOT KEY FOR BRIDGE"));
        Add(Constants.Hotkeys.KeyF3, () => logger.LogInformation("HOT KEY FOR WINDOWS"));
        Add(Constants.Hotkeys.KeyF4, () => logger.LogInformation("HOT KEY FOR COMMAND"));
        Add(Constants.Hotkeys.KeyF12, () => logger.LogInformation("HOT KEY FOR STOP ALL"));
    }
}
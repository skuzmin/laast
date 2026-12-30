using System;
using Avalonia.Controls;
using Laast.Client.Enums;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public sealed class HotkeyBindingsService(IHotkeyService hotkey, ILogger logger, IBridgeService bridgeService)
    : IHotkeyBindingService
{
    public void Attach(Window window)
    {
        const HotkeyModifiers mods = HotkeyModifiers.Control | HotkeyModifiers.Alt;

        void Add(HotkeyButton key, Action action)
        {
            hotkey.Register(window, mods, key, action);
        }

        Add(HotkeyButton.F1, () => logger.LogInformation("HOT KEY FOR PILOT"));
        Add(HotkeyButton.F2, () =>
        {
            if (bridgeService.IsStarted)
            {
                bridgeService.Stop();
            }
            else
            {
                bridgeService.Start();
            }
        });
        Add(HotkeyButton.F3, () => logger.LogInformation("HOT KEY FOR WINDOWS"));
        Add(HotkeyButton.F4, () => logger.LogInformation("HOT KEY FOR COMMAND"));
        Add(HotkeyButton.F12, () => logger.LogInformation("HOT KEY FOR STOP ALL"));
    }
}
using System;
using Avalonia.Controls;
using Laast.Client.Enums;

namespace Laast.Client.Services;

public interface IHotkeyService : IDisposable
{
    void Register(Window window, HotkeyModifiers mod, HotkeyButton key, Action action);
}
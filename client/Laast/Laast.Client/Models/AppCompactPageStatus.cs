using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Laast.Client.Models;

public class AppCompactPageStatus(string actionHotkey, string iconName, bool isActive)
{
    public string ActionHotkey { get; } = actionHotkey;
    public bool IsActive { get; } = isActive;

    public Bitmap Image { get; } =
        new(AssetLoader.Open(new Uri($"avares://Laast.Client/Assets/Icons/{iconName}")));
}
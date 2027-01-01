using Avalonia.Controls;
using Laast.Client.Models;

namespace Laast.Client.Services;

public interface IWindowService
{
    void SaveWindowPosition(bool isCompactMode, WindowPosition point);
    void ApplyWindowPosition(Window window, bool isCompactMode = false);
}
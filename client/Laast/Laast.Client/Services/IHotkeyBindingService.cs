using Avalonia.Controls;

namespace Laast.Client.Services;

public interface IHotkeyBindingService
{
    void Attach(Window window);
}
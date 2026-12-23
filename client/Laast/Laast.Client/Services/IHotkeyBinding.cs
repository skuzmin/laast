using Avalonia.Controls;

namespace Laast.Client.Services;

public interface IHotkeyBinding
{
    void Attach(Window window);
}
using Avalonia.Controls;
using Avalonia.Input;
using Laast.Client.ViewModels;

namespace Laast.Client.Controls;

public partial class CompactMode : UserControl
{
    private Window? Host => TopLevel.GetTopLevel(this) as Window;

    public CompactMode()
    {
        InitializeComponent();
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || Host is not { } window)
        {
            return;
        }

        if (e.ClickCount == 2 && DataContext is MainWindowViewModel vm)
        {
            vm.IsCompactMode = false;
            vm.ApplyWindowPosition(window);
        }
        else
        {
            window.BeginMoveDrag(e);
        }
    }
}
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Laast.Client.Helpers;

namespace Laast.Client.Controls;

public sealed class CoordinatesPickerOverlayWindow : Window
{
    public event Action<PixelPoint>? PointPicked;
    public event Action? Cancelled;

    public CoordinatesPickerOverlayWindow()
    {
        WindowDecorations = WindowDecorations.None;
        Topmost = true;
        CanResize = false;
        ShowInTaskbar = false;
        Focusable = true;
        WindowState = WindowState.FullScreen;
        WindowStartupLocation = WindowStartupLocation.Manual;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        Background = new SolidColorBrush(Colors.Black, 0.5);
        Cursor = AppCursors.TargetCursor;
        Content = new Border
        {
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
            Margin = new Thickness(0, 40, 0, 0),
            Padding = new Thickness(20, 12),
            CornerRadius = new CornerRadius(8),
            Background = new SolidColorBrush(Colors.Red, 0.5),
            IsHitTestVisible = false,
            Child = new TextBlock
            {
                Text = "Left click: Select point\nRight click or Esc: Cancel",
                Foreground = Brushes.White,
                FontSize = 18,
                TextAlignment = TextAlignment.Center
            }
        };
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        Activate();
        Focus();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.InitialPressMouseButton == MouseButton.Left)
        {
            PointPicked?.Invoke(this.PointToScreen(e.GetPosition(this)));
        }
        else if (e.InitialPressMouseButton == MouseButton.Right)
        {
            Cancelled?.Invoke();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape)
        {
            Cancelled?.Invoke();
        }
    }
}
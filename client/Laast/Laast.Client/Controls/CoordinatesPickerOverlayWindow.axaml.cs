using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace Laast.Client.Controls;

public sealed partial class CoordinatesPickerOverlayWindow : Window
{
    public event Action<PixelPoint>? PointPicked;
    public event Action? Cancelled;
    protected override Type StyleKeyOverride => typeof(CoordinatesPickerOverlayWindow);
    public CoordinatesPickerOverlayWindow()
    {
        InitializeComponent();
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
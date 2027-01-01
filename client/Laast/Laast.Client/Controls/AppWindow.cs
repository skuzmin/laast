using System;
using Avalonia;
using Avalonia.Controls;
using Laast.Client.Helpers;

namespace Laast.Client.Controls;

public class AppWindow : Window
{
    protected override Type StyleKeyOverride => typeof(AppWindow);

    public static readonly StyledProperty<bool> IsTitleBarVisibleProperty =
        AvaloniaProperty.Register<TitleBar, bool>(nameof(IsTitleBarVisible), defaultValue: true);

    public bool IsTitleBarVisible
    {
        get => GetValue(IsTitleBarVisibleProperty);
        set => SetValue(IsTitleBarVisibleProperty, value);
    }

    protected AppWindow()
    {
        Cursor = AppCursors.DefaultCursor;
        // Win32Properties.AddWindowStylesCallback(this,
        //     (style, exStyle) => (style | 0x00C00000 | 0x00020000 | 0x00080000, exStyle));
    }

    public virtual void Minimize() => WindowState = WindowState.Minimized;
}
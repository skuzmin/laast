using System;
using Avalonia.Controls;
using Laast.Client.Helpers;

namespace Laast.Client.Controls;

public class AppWindow : Window
{
    protected override Type StyleKeyOverride => typeof(AppWindow);

    protected AppWindow()
    {
        Cursor = AppCursors.DefaultCursor;
        Win32Properties.AddWindowStylesCallback(this,
            (style, exStyle) => (style | 0x00C00000 | 0x00020000 | 0x00080000, exStyle));
    }
}
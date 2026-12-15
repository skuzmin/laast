using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Laast.Client.Controls;

namespace Laast.Client.Services;

public class CoordinatesPickerPickerService : ICoordinatesPickerService
{
    public async Task<PixelPoint?> PickCoordinates()
    {
        var owner = GetOwner();
        var tcs = new TaskCompletionSource<PixelPoint?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var overlay = new CoordinatesPickerOverlayWindow();

        overlay.PointPicked += p => tcs.TrySetResult(p);
        overlay.Cancelled += () => tcs.TrySetResult(null);

        owner.Hide();
        try
        {
            overlay.Show();
            return await tcs.Task;
        }
        finally
        {
            owner.WindowState = WindowState.Normal;
            owner.Show();
            overlay.Close();
            owner.Activate();
        }
    }

    private static Window GetOwner() =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow
        ?? throw new InvalidOperationException("Main window not found.");
}
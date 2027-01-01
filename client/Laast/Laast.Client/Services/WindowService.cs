using Avalonia;
using Avalonia.Controls;
using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class WindowService : IWindowService
{
    private readonly IAppConfigService _appConfigService;
    private readonly ILogger _logger;
    private WindowConfiguration Configuration => _appConfigService.Configuration.WindowConfiguration;

    public WindowService(IAppConfigService appConfigService, ILogger logger)
    {
        _appConfigService = appConfigService;
        _logger = logger;
    }

    public void SaveWindowPosition(bool isCompactMode, WindowPosition point)
    {
        if (isCompactMode)
        {
            Configuration.CompactWindowPosition = point;
        }
        else
        {
            Configuration.MainWindowPosition = point;
        }

        _appConfigService.SaveConfig();
        _logger.LogInformation("Window position has been saved");
    }

    public void ApplyWindowPosition(Window window, bool isCompactMode = false)
    {
        var windowPosition = isCompactMode
            ? Configuration.CompactWindowPosition
            : Configuration.MainWindowPosition;

        if (windowPosition is null)
        {
            return;
        }

        var point = new PixelPoint(windowPosition.X, windowPosition.Y);
        if (window.Screens.ScreenFromPoint(point) is null)
        {
            if (isCompactMode)
            {
                Configuration.CompactWindowPosition = null;
            }
            else
            {
                Configuration.MainWindowPosition = null;
            }

            return;
        }

        window.Position = point;
    }
}
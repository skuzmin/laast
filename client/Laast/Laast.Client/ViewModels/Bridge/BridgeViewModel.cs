using CommunityToolkit.Mvvm.ComponentModel;
using Laast.Client.Models;
using Laast.Client.Services;
using Laast.Client.ViewModels.Common;

namespace Laast.Client.ViewModels.Bridge;

public partial class BridgeViewModel : ViewModelBase
{
    private readonly IBridgeService _bridgeService;
    private readonly BridgeConfiguration _config;
    [ObservableProperty] public partial bool InterceptMouseInput { get; set; }
    [ObservableProperty] public partial bool InterceptKeyboardInput { get; set; }

    public BridgeViewModel(IBridgeService bridgeService)
    {
        _bridgeService = bridgeService;
        _config = bridgeService.Configuration;
        InterceptMouseInput = _config.InterceptMouseInput;
        InterceptKeyboardInput = _config.InterceptKeyboardInput;
    }

    partial void OnInterceptMouseInputChanged(bool value)
    {
        if (_config.InterceptMouseInput == value)
        {
            return;
        }

        _config.InterceptMouseInput = value;
        _bridgeService.SaveConfiguration(_config);
    }

    partial void OnInterceptKeyboardInputChanged(bool value)
    {
        if (_config.InterceptKeyboardInput == value)
        {
            return;
        }

        _config.InterceptKeyboardInput = value;
        _bridgeService.SaveConfiguration(_config);
    }
}
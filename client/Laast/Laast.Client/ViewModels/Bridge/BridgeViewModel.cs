using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Models;
using Laast.Client.Services;
using Laast.Client.ViewModels.Common;

namespace Laast.Client.ViewModels.Bridge;

public partial class BridgeViewModel : ViewModelBase, IDisposable
{
    private readonly IBridgeService _bridgeService;
    private readonly BridgeConfiguration _config;
    [ObservableProperty] public partial bool InterceptMouseInput { get; set; }
    [ObservableProperty] public partial bool InterceptKeyboardInput { get; set; }
    [ObservableProperty] public partial bool IsStarted { get; set; }

    public BridgeViewModel(IBridgeService bridgeService)
    {
        _bridgeService = bridgeService;
        _config = bridgeService.Configuration;
        InterceptMouseInput = _config.InterceptMouseInput;
        InterceptKeyboardInput = _config.InterceptKeyboardInput;
        IsStarted = bridgeService.IsStarted;
        bridgeService.StatusChanged += OnStatusChanged;
    }

    private void OnStatusChanged()
    {
        IsStarted = _bridgeService.IsStarted;
    }

    [RelayCommand]
    private void Start()
    {
        _bridgeService.Start();
    }
    
    [RelayCommand]
    private void Stop()
    {
        _bridgeService.Stop();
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

    public void Dispose()
    {
        _bridgeService.StatusChanged -= OnStatusChanged;
    }
}
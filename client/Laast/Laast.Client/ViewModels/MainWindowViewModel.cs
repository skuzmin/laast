using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.Client.Services;
using Laast.Client.ViewModels.Bridge;
using Laast.Client.ViewModels.Commands;
using Laast.Client.ViewModels.Common;
using Laast.Client.ViewModels.Pilot;
using Laast.Client.ViewModels.Settings;
using Laast.Client.ViewModels.Windows;

namespace Laast.Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ISettingsService _settingsService;
    private readonly IBridgeService _bridgeService;
    private readonly INavigationService _navigationService;
    private readonly IWindowService _windowService;

    [ObservableProperty]
    public partial IReadOnlyList<AppCompactPageStatus> AppCompactPageStatusList { get; private set; }

    public bool UseCompactMode => _settingsService.Configuration.GeneralConfiguration.MinimizeMode ==
                                  Constants.MinimizeModes.Compact;

    [ObservableProperty] public partial bool IsCompactMode { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPilotActive))]
    [NotifyPropertyChangedFor(nameof(IsBridgeActive))]
    [NotifyPropertyChangedFor(nameof(IsWindowsActive))]
    [NotifyPropertyChangedFor(nameof(IsCommandsActive))]
    [NotifyPropertyChangedFor(nameof(IsSettingsActive))]
    public partial ViewModelBase? CurrentPage { get; set; }

    public bool IsPilotActive => CurrentPage is PilotViewModel or PilotConfigViewModel;
    public bool IsBridgeActive => CurrentPage is BridgeViewModel;
    public bool IsWindowsActive => CurrentPage is WindowsViewModel;
    public bool IsCommandsActive => CurrentPage is CommandsViewModel;
    public bool IsSettingsActive => CurrentPage is SettingsViewModel;

    public MainWindowViewModel(INavigationService navigation, ISettingsService settingsService,
        IWindowService windowService, IBridgeService bridgeService)
    {
        _settingsService = settingsService;
        _bridgeService = bridgeService;
        _navigationService = navigation;
        AppCompactPageStatusList = GenerateCompactPageStatusList();
        _windowService = windowService;
        navigation.PageChanged += page => CurrentPage = page;
        bridgeService.StatusChanged += () => AppCompactPageStatusList = GenerateCompactPageStatusList();
        navigation.NavigateToDefaultPage();
    }


    private ObservableCollection<AppCompactPageStatus> GenerateCompactPageStatusList()
    {
        return
        [
            new AppCompactPageStatus(Constants.AppActions.Pilot, Constants.PageIcons.Pilot, false),
            new AppCompactPageStatus(Constants.AppActions.Bridge, Constants.PageIcons.Bridge, _bridgeService.IsStarted),
            new AppCompactPageStatus(Constants.AppActions.Windows, Constants.PageIcons.Windows, false),
            new AppCompactPageStatus(Constants.AppActions.Command, Constants.PageIcons.Commands, false)
        ];
    }

    [RelayCommand]
    private void Navigate(AppPage page) => _navigationService.TryToNavigate(page);

    public void SaveWindowPosition(bool isCompactMode, WindowPosition point)
    {
        _windowService.SaveWindowPosition(isCompactMode, point);
    }

    public void ApplyWindowPosition(Window window, bool isCompactMode = false)
    {
        _windowService.ApplyWindowPosition(window, isCompactMode);
    }
}
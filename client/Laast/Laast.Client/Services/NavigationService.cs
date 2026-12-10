using System;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.Client.ViewModels.Bridge;
using Laast.Client.ViewModels.Commands;
using Laast.Client.ViewModels.Common;
using Laast.Client.ViewModels.Pilot;
using Laast.Client.ViewModels.Settings;
using Laast.Client.ViewModels.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

internal partial class NavigationService : ObservableObject, INavigationService
{
    private readonly IServiceProvider _services;
    private readonly ILogger _logger;
    public ICommand NavigateToPageCommand { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPilotActive))]
    [NotifyPropertyChangedFor(nameof(IsBridgeActive))]
    [NotifyPropertyChangedFor(nameof(IsWindowsActive))]
    [NotifyPropertyChangedFor(nameof(IsCommandsActive))]
    [NotifyPropertyChangedFor(nameof(IsSettingsActive))]
    public partial ViewModelBase? CurrentPage { get; private set; }

    public bool IsPilotActive => CurrentPage is PilotViewModel or PilotConfigViewModel;
    public bool IsBridgeActive => CurrentPage is BridgeViewModel;
    public bool IsWindowsActive => CurrentPage is WindowsViewModel;
    public bool IsCommandsActive => CurrentPage is CommandsViewModel;
    public bool IsSettingsActive => CurrentPage is SettingsViewModel;

    public NavigationService(IServiceProvider services, ILogger logger)
    {
        _services = services;
        _logger = logger;
        NavigateToPageCommand = new RelayCommand<AppPage>(
            page => TryToNavigate(page),
            canExecute: CanNavigateToPage);
    }

    public void NavigateToDefaultPage()
    {
        NavigateTo<PilotViewModel>();
    }

    public bool TryToNavigate(AppPage page, object? parameter = null)
    {
        if (CurrentPage is { HasUnsavedChanges: true })
        {
            _ = NavigateAsync(page, parameter);
            return false;
        }

        switch (page)
        {
            case AppPage.Pilot:
                NavigateTo<PilotViewModel>();
                break;
            case AppPage.PilotConfig:
                if (parameter is PilotConfiguration config)
                {
                    NavigateTo<PilotConfigViewModel>(config);
                }
                else
                {
                    NavigateTo<PilotConfigViewModel>();
                }

                break;
            case AppPage.Bridge:
                NavigateTo<BridgeViewModel>();
                break;
            case AppPage.Windows:
                NavigateTo<WindowsViewModel>();
                break;
            case AppPage.Commands:
                NavigateTo<CommandsViewModel>();
                break;
            case AppPage.Settings:
                NavigateTo<SettingsViewModel>();
                break;
            default:
                NavigateToDefaultPage();
                break;
        }

        return true;
    }

    private async Task NavigateAsync(AppPage page, object? parameter = null)
    {
        if (CurrentPage == null || !await CurrentPage.CanNavigateAwayAsync())
        {
            return;
        }

        TryToNavigate(page, parameter);
    }

    private bool CanNavigateToPage(AppPage page)
    {
        return page switch
        {
            AppPage.Pilot => !IsPilotActive,
            AppPage.Settings => !IsSettingsActive,
            AppPage.Bridge => !IsBridgeActive,
            AppPage.Windows => !IsWindowsActive,
            AppPage.Commands => !IsCommandsActive,
            _ => true
        };
    }

    private void NavigateTo<T>() where T : ViewModelBase
    {
        if (CurrentPage is IDisposable page)
        {
            page.Dispose();
        }

        CurrentPage = _services.GetRequiredService<T>();
        _logger.LogInformation("Navigate to page: {page}", typeof(T).Name);
    }

    private void NavigateTo<T>(object param) where T : ViewModelBase
    {
        CurrentPage = ActivatorUtilities.CreateInstance<T>(_services, param);
        _logger.LogInformation("Navigate to page: {page}", typeof(T).Name);
    }
}
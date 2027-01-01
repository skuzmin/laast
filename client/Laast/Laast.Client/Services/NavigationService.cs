using System;
using System.Threading.Tasks;
using System.Windows.Input;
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

internal class NavigationService : INavigationService
{
    private readonly IServiceProvider _services;
    private readonly ILogger _logger;
    public ICommand NavigateToPageCommand { get; }
    public event Action<ViewModelBase>? PageChanged;
    private ViewModelBase? _currentPage;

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
        if (_currentPage is { HasUnsavedChanges: true })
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
        if (_currentPage == null || !await _currentPage.CanNavigateAwayAsync())
        {
            return;
        }

        TryToNavigate(page, parameter);
    }

    private bool CanNavigateToPage(AppPage page)
    {
        return page switch
        {
            AppPage.Pilot => _currentPage is not PilotViewModel or PilotConfigViewModel,
            AppPage.Settings => _currentPage is not SettingsViewModel,
            AppPage.Bridge => _currentPage is not BridgeViewModel,
            AppPage.Windows => _currentPage is not WindowsViewModel,
            AppPage.Commands => _currentPage is not SettingsViewModel,
            _ => true
        };
    }

    private void NavigateTo<T>() where T : ViewModelBase
    {
        if (_currentPage is IDisposable page)
        {
            page.Dispose();
        }

        _currentPage = _services.GetRequiredService<T>();
        PageChanged?.Invoke(_currentPage);
        _logger.LogInformation("Navigate to page: {page}", typeof(T).Name);
    }

    private void NavigateTo<T>(object param) where T : ViewModelBase
    {
        _currentPage = ActivatorUtilities.CreateInstance<T>(_services, param);
        PageChanged?.Invoke(_currentPage);
        _logger.LogInformation("Navigate to page: {page}", typeof(T).Name);
    }
}
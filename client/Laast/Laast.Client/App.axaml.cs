using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Laast.Client.Services;
using Laast.Client.ViewModels;
using Laast.Client.ViewModels.Bridge;
using Laast.Client.ViewModels.Commands;
using Laast.Client.ViewModels.Settings;
using Laast.Client.ViewModels.Windows;
using Laast.Client.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PilotConfigViewModel = Laast.Client.ViewModels.Pilot.PilotConfigViewModel;
using PilotViewModel = Laast.Client.ViewModels.Pilot.PilotViewModel;

namespace Laast.Client;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Directory.CreateDirectory(Constants.AppDataPath);
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        var services = serviceCollection.BuildServiceProvider();
        services.GetRequiredService<IAppConfigService>().InitConfig();
        services.GetRequiredService<ILogger>().LogInformation("======= App Start =======");
        services.GetRequiredService<ISettingsService>().ApplySettings();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = services.GetRequiredService<MainWindow>();
            services.GetRequiredService<IWindowService>().ApplyWindowPosition(window);
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => services.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }


    private static void ConfigureServices(IServiceCollection services)
    {
        // Services
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<ILogger, AppLogger>();
        services.AddSingleton<IPilotService, PilotService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IAppConfigService, AppConfigService>();
        services.AddSingleton<IConfirmationDialogService, ConfirmationDialogService>();
        services.AddSingleton<ICoordinatesPickerService, CoordinatesPickerPickerService>();
        services.AddSingleton<IBoardService, BoardService>();
        services.AddSingleton<ITaskRunnerService, TaskRunnerService>();
        services.AddSingleton<ITopLevelService, TopLevelService>();
        services.AddSingleton<IBridgeService, BridgeService>();
        services.AddSingleton<IWindowService, WindowService>();
        if (OperatingSystem.IsWindows())
        {
            services.AddSingleton<IHotkeyService, WindowsHotkeyService>();
            services.AddSingleton<IInputHookService, WindowsInputHookService>();
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.AddSingleton<IHotkeyService, MacHotkeyService>();
            services.AddSingleton<IInputHookService, MacInputHookServiceService>();
        }

        services.AddSingleton<IHotkeyBindingService, HotkeyBindingsService>();

        // ViewModels
        services.AddSingleton<MainWindowViewModel>();
        services.AddTransient<PilotViewModel>();
        services.AddTransient<PilotConfigViewModel>();
        services.AddTransient<BridgeViewModel>();
        services.AddTransient<WindowsViewModel>();
        services.AddTransient<CommandsViewModel>();
        services.AddTransient<SettingsViewModel>();
        // View
        services.AddSingleton<MainWindow>();
    }
}
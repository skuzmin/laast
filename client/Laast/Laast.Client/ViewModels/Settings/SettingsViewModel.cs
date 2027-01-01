using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.Client.Services;
using Laast.Client.ViewModels.Common;
using Laast.ProtocolGenerator.Generated;
using Microsoft.Extensions.Logging;

namespace Laast.Client.ViewModels.Settings;

public partial class SettingsViewModel : ViewModelBase, IDisposable
{
    private readonly ITopLevelService _topLevelService;
    private readonly IBoardService _boardService;
    private readonly ISettingsService _settingsService;
    private readonly ILogger _logger;
    private readonly SettingsConfiguration _config;
    [ObservableProperty] public partial bool IsBoardConnected { get; set; }
    [ObservableProperty] public partial string? PortName { get; set; }
    [ObservableProperty] public partial string? FirmwareVersion { get; set; }
    public Field<string?> DebugLevel { get; }
    public Field<string?> MinimizeMode { get; }
    public string ProtocolVersion { get; init; } = LaastProtocol.Commands.PROTOCOL_VERSION;
    public IReadOnlyList<string> DebugLevels { get; private set; }
    public IReadOnlyList<string> MinimizeModes { get; private set; }
    public IReadOnlyList<AppAction> AppHotkeys { get; private set; }

    public SettingsViewModel(ITopLevelService topLevelService, IBoardService boardService,
        ISettingsService settingsService, ILogger logger)
    {
        _topLevelService = topLevelService;
        _boardService = boardService;
        _logger = logger;
        _settingsService = settingsService;
        _config = settingsService.Configuration;
        _boardService.StatusChanged += UpdateBoardStatus;
        DebugLevels = settingsService.DebugLevels;
        MinimizeModes = settingsService.MinimizeModes;
        AppHotkeys =
        [
            new AppAction("Pilot", Constants.AppActions.Pilot),
            new AppAction("Bridge", Constants.AppActions.Bridge),
            new AppAction("Windows", Constants.AppActions.Windows),
            new AppAction("Commands", Constants.AppActions.Command),
            new AppAction("Stop All", Constants.AppActions.StopAll)
        ];
        DebugLevel = Field.Create(_config.GeneralConfiguration.DebugLevel)!;
        MinimizeMode = Field.Create(_config.GeneralConfiguration.MinimizeMode)!;
        DebugLevel.ValueChanged += OnDebugLevelChanged;
        MinimizeMode.ValueChanged += OnMinimizeModeChanged;
        UpdateBoardStatus();
    }

    private void OnDebugLevelChanged(Field<string?> obj)
    {
        _logger.LogInformation("Debug level changed to: {Level}", obj.Value);
        Save();
    }

    private void OnMinimizeModeChanged(Field<string?> obj)
    {
        _logger.LogInformation("Minimize mode changed to: {Mode}", obj.Value);
        Save();
    }

    private void UpdateBoardStatus()
    {
        IsBoardConnected = _boardService.Status == BoardsStatus.Connected;
        PortName = _boardService.Port;
        FirmwareVersion = _boardService.FirmwareVersion;
    }

    public void Dispose()
    {
        _boardService.StatusChanged -= UpdateBoardStatus;
        DebugLevel.ValueChanged -= OnDebugLevelChanged;
        MinimizeMode.ValueChanged -= OnMinimizeModeChanged;
    }

    private void Save()
    {
        _config.GeneralConfiguration.DebugLevel = DebugLevel.Value!;
        _config.GeneralConfiguration.MinimizeMode = MinimizeMode.Value!;
        _settingsService.SaveConfiguration(_config);
    }

    [RelayCommand]
    private void FindAndConnect()
    {
        _boardService.TryFindAndConnect();
    }

    [RelayCommand]
    private void OpenConfigFolder()
    {
        _logger.LogInformation("Open folder with configurations");
        var launcher = _topLevelService.GetTopLevel()?.Launcher;
        launcher?.LaunchDirectoryInfoAsync(new DirectoryInfo(Constants.AppDataPath));
    }
}
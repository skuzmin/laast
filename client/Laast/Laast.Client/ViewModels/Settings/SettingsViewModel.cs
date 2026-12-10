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

namespace Laast.Client.ViewModels.Settings;

public partial class SettingsViewModel : ViewModelBase, IDisposable
{
    private readonly ITopLevelService _topLevelService;
    private readonly IBoardService _boardService;
    private readonly ISettingsService _settingsService;
    private SettingsConfiguration _config;
    [ObservableProperty] private bool _isBoardConnected;
    [ObservableProperty] private string? _portName;
    public Field<string> DebugLevel { get; set; }
    public string ProtocolVersion { get; init; } = LaastProtocol.Commands.PROTOCOL_VERSION;
    public IReadOnlyList<string> DebugLevels { get; private set; }

    public SettingsViewModel(ITopLevelService topLevelService, IBoardService boardService,
        ISettingsService settingsService)
    {
        _topLevelService = topLevelService;
        _boardService = boardService;
        _settingsService = settingsService;
        _config = settingsService.Configuration;
        _boardService.StatusChanged += UpdateBoardStatus;
        DebugLevels = settingsService.DebugLevels;
        DebugLevel = Field.Create(_config.GeneralConfiguration.DebugLevel);
        UpdateBoardStatus();
    }

    private void UpdateBoardStatus()
    {
        IsBoardConnected = _boardService.Status == BoardsStatus.Connected;
        PortName = _boardService.Port;
    }

    public void Dispose()
    {
        _boardService.StatusChanged -= UpdateBoardStatus;
    }

    [RelayCommand]
    private void FindAndConnect()
    {
        _boardService.FindAndConnect();
    }

    [RelayCommand]
    private void OpenConfigFolder()
    {
        var launcher = _topLevelService.GetTopLevel()?.Launcher;
        launcher?.LaunchDirectoryInfoAsync(new DirectoryInfo(Constants.AppDataPath));
    }

    [RelayCommand]
    private void Save()
    {
        _config.GeneralConfiguration.DebugLevel = DebugLevel.Value;
        _settingsService.SaveConfiguration(_config);
    }
}
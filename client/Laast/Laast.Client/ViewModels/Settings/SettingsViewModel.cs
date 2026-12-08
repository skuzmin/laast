using System;
using System.IO;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Enums;
using Laast.Client.Services;
using Laast.Client.ViewModels.Common;
using Laast.ProtocolGenerator.Generated;

namespace Laast.Client.ViewModels.Settings;

public partial class SettingsViewModel : ViewModelBase, IDisposable
{
    private readonly ITopLevelService _topLevelService;
    private readonly IBoardService _boardService;
    [ObservableProperty] private bool _isBoardConnected;
    [ObservableProperty] private string _portName;
    public string ProtocolVersion { get; init; } = LaastProtocol.Commands.PROTOCOL_VERSION;

    public SettingsViewModel(ITopLevelService topLevelService, IBoardService boardService)
    {
        _topLevelService = topLevelService;
        _boardService = boardService;
        _boardService.StatusChanged += UpdateBoardStatus;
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
}
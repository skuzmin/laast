using System.IO;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Services;
using Laast.Client.ViewModels.Common;

namespace Laast.Client.ViewModels.Settings;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly ITopLevelService _topLevelService;

    public SettingsViewModel(ITopLevelService topLevelService)
    {
        _topLevelService = topLevelService;
    }

    [RelayCommand]
    private void OpenConfigFolder()
    {
        var launcher = _topLevelService.GetTopLevel()?.Launcher;
        launcher?.LaunchDirectoryInfoAsync(new DirectoryInfo(Constants.AppDataPath));
    }
}
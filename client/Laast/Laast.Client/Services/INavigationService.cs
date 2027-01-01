using System;
using System.Windows.Input;
using Laast.Client.Enums;
using Laast.Client.ViewModels.Common;


namespace Laast.Client.Services;

public interface INavigationService
{
    event Action<ViewModelBase>? PageChanged;
    public ICommand NavigateToPageCommand { get; }
    void NavigateToDefaultPage();
    bool TryToNavigate(AppPage page, object? parameter = null);
}
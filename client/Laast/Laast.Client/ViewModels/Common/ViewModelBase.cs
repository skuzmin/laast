using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Laast.Client.ViewModels.Common;

public abstract class ViewModelBase : ObservableObject
{
    public virtual bool HasUnsavedChanges => false;
    public virtual Task<bool> CanNavigateAwayAsync() => Task.FromResult(true);
}
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Laast.Client.Models;
using Laast.Client.Views.Dialogs;

namespace Laast.Client.Services;

public class ConfirmationDialogService : IConfirmationDialogService
{
    private Task<bool>? _dialog;

    public Task<bool> ConfirmAsync(ConfirmationDialogConfig config)
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime
            {
                MainWindow: { } owner
            } || _dialog is { IsCompleted: false })
        {
            return Task.FromResult(false);
        }

        _dialog = new ConfirmationDialog(config).ShowDialog<bool>(owner);
        return _dialog;
    }
}
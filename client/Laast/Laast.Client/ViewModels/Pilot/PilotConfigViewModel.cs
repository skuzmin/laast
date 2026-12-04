using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.Client.Services;
using Laast.Client.ViewModels.Common;

namespace Laast.Client.ViewModels.Pilot;

public partial class PilotConfigViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly IPilotService _pilotService;
    private readonly IConfirmationDialogService _confirmationDialogService;
    private readonly PilotConfiguration _config;
    public ObservableCollection<PilotConfigItemViewModel> Actions { get; }
    private readonly PilotConfigItemContext _itemContext;
    private bool _isBulkUpdate;
    [ObservableProperty] private Field<string> _name;
    [ObservableProperty] private bool _isListExpanded;
    private bool _isDirty;
    public override bool HasUnsavedChanges => _isDirty || Name.IsDirty || Actions.Any(a => a.IsDirty());

    public PilotConfigViewModel(
        INavigationService navigationService,
        IConfirmationDialogService confirmationDialogService,
        ICoordinatesPickerService coordinatesPickerService,
        IPilotService pilotService,
        PilotConfiguration? pilotConfiguration = null)
    {
        pilotConfiguration ??= new PilotConfiguration();
        _name = Field.Create(pilotConfiguration.Name);
        _config = pilotConfiguration;
        _navigationService = navigationService;
        _pilotService = pilotService;
        _confirmationDialogService = confirmationDialogService;
        _itemContext = new PilotConfigItemContext(
            SelectClickPosition: coordinatesPickerService.PickCoordinates,
            ExpandedChanged: OnItemExpandedChanged,
            RemoveAction: RemoveAction);
        _isBulkUpdate = false;
        _isDirty = false;
        Actions = [.. pilotConfiguration.Actions.Select(item => new PilotConfigItemViewModel(item, _itemContext))];
        OnItemExpandedChanged();
    }

    [RelayCommand]
    private void Back() => _navigationService.TryToNavigate(AppPage.Pilot);

    [RelayCommand]
    private void AddNewAction()
    {
        var newAction = PilotConfigItemViewModel.CreateEmpty(_itemContext);
        newAction.IsExpanded = true;
        _isDirty = true;
        Actions.Add(newAction);
        OnItemExpandedChanged();
    }

    [RelayCommand]
    private void ToggleExpandCollapseAll()
    {
        _isBulkUpdate = true;
        foreach (var action in Actions)
        {
            action.IsExpanded = !IsListExpanded;
        }

        _isBulkUpdate = false;
        OnItemExpandedChanged();
    }

    [RelayCommand]
    private void Save()
    {
        var results = Actions.Select(a => a.Validate()).ToList();
        var isActionValid = results.All(r => r);
        if (!Name.Validate() || !isActionValid)
        {
            return;
        }

        _config.Name = Name.Value;
        _config.Actions = [.. Actions.Select(a => a.GetSaveObj())];
        _pilotService.SaveConfiguration(_config);
        ResetIsDirty();
        _navigationService.TryToNavigate(AppPage.Pilot);
    }

    public override async Task<bool> CanNavigateAwayAsync()
    {
        var result = await _confirmationDialogService.ConfirmAsync(new ConfirmationDialogConfig
        {
            Title = "Unsaved changes",
            Message = "All unsaved changes will be lost.",
            SubMessage = "Are you sure you want to discard changes?",
            ConfirmButtonText = "Discard",
            CancelButtonText = "Cancel"
        });
        if (result)
        {
            ResetIsDirty();
        }

        return result;
    }

    private void ResetIsDirty()
    {
        Name.IsDirty = false;
        _isDirty = false;
        foreach (var action in Actions)
        {
            action.ResetIsDirty();
        }
    }

    private void OnItemExpandedChanged()
    {
        if (_isBulkUpdate)
        {
            return;
        }

        IsListExpanded = Actions.All(item => item.IsExpanded);
    }

    private async Task RemoveAction(PilotConfigItemViewModel action)
    {
        var dialogConfig = new ConfirmationDialogConfig()
        {
            Title = "Delete Pilot Action",
            Message = "Are you sure want to delete action ?",
            SubMessage = action.Description,
            ConfirmButtonText = "Delete",
            CancelButtonText = "Cancel"
        };

        if (await _confirmationDialogService.ConfirmAsync(dialogConfig))
        {
            _isDirty = true;
            Actions.Remove(action);
            OnItemExpandedChanged();
        }
    }
}
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.Client.ViewModels.Common;

namespace Laast.Client.ViewModels.Pilot;

public partial class PilotConfigItemViewModel : ObservableObject
{
    public Field<PilotActionType?> ActionType { get; }
    public Field<string> Key { get; }
    public Field<int?> PositionX { get; }
    public Field<int?> PositionY { get; }
    public Field<int?> DispersionPx { get; }
    public Field<int?> IntervalMinMs { get; }
    public Field<int?> IntervalMaxMs { get; }
    public string Description { get; set; }
    private readonly PilotConfigItemContext _context;
    [ObservableProperty] public partial bool IsExpanded { get; set; }
    [ObservableProperty] public partial bool IsValid { get; private set; }

    public PilotConfigItemViewModel(PilotAction model, PilotConfigItemContext context)
    {
        _context = context;
        ActionType = Field.Create(model.ActionType);
        Key = Field.Create(model.Key);
        PositionX = Field.Create(model.PositionX);
        PositionY = Field.Create(model.PositionY);
        DispersionPx = Field.Create(model.DispersionPx);
        IntervalMinMs = Field.Create(model.IntervalMinMs);
        IntervalMaxMs = Field.Create(model.IntervalMaxMs);
        Description = model.Description;

        ActionType.ValueChanged += OnActionTypeChanged;
        ActionType.ValueChanged += OnValueChanged;
        Key.ValueChanged += OnValueChanged;
        PositionX.ValueChanged += OnValueChanged;
        PositionY.ValueChanged += OnValueChanged;
        DispersionPx.ValueChanged += OnValueChanged;
        IntervalMinMs.ValueChanged += OnValueChanged;
        IntervalMaxMs.ValueChanged += OnValueChanged;
        IsValid = true;
    }

    partial void OnIsExpandedChanged(bool value)
    {
        _context.ExpandedChanged();
    }

    public static PilotConfigItemViewModel CreateEmpty(PilotConfigItemContext context)
        => new(new PilotAction(), context);

    public PilotAction GetSaveObj()
        => new()
        {
            ActionType = ActionType.Value,
            Key = Key.Value,
            PositionX = PositionX.Value,
            PositionY = PositionY.Value,
            IntervalMinMs = IntervalMinMs.Value,
            IntervalMaxMs = IntervalMaxMs.Value,
            DispersionPx = DispersionPx.Value
        };

    public bool Validate()
    {
        var isActionKeyValid = ActionType.Validate() & Key.Validate();
        var isIntervalValid = IntervalMinMs.Validate() & IntervalMaxMs.Validate();
        var isPositionValid = ActionType.Value == PilotActionType.Keyboard ||
                              PositionX.Validate() & PositionY.Validate() & DispersionPx.Validate();

        IsValid = isPositionValid & isActionKeyValid & isIntervalValid;
        return IsValid;
    }

    public bool IsDirty()
    {
        return ActionType.IsDirty || Key.IsDirty || IntervalMinMs.IsDirty || IntervalMaxMs.IsDirty ||
               PositionX.IsDirty || PositionY.IsDirty || DispersionPx.IsDirty;
    }

    public void ResetIsDirty()
    {
        ActionType.ResetIsDirty();
        Key.ResetIsDirty();
        IntervalMinMs.ResetIsDirty();
        IntervalMaxMs.ResetIsDirty();
        PositionX.ResetIsDirty();
        PositionY.ResetIsDirty();
        DispersionPx.ResetIsDirty();
    }

    private void OnValueChanged<T>(Field<T> value)
    {
        IsValid = ActionType.IsValid && Key.IsValid && IntervalMinMs.IsValid && IntervalMaxMs.IsValid
                  && (ActionType.Value == PilotActionType.Keyboard ||
                      PositionX.IsValid && PositionY.IsValid && DispersionPx.IsValid);
    }

    private void OnActionTypeChanged<T>(Field<T> value)
    {
        Key.Value = "";
        PositionX.Value = null;
        PositionY.Value = null;
        DispersionPx.Value = null;
    }

    [RelayCommand]
    private async Task SelectClickPosition()
    {
        var result = await _context.SelectClickPosition();
        if (result is { } p)
        {
            PositionX.Value = p.X;
            PositionY.Value = p.Y;
        }
    }

    [RelayCommand]
    private void RemoveAction() => _context.RemoveAction(this);
}
using Laast.Client.Enums;

namespace Laast.Client.Models;

public class PilotAction
{
    public PilotActionType? ActionType { get; init; }
    public string Key { get; init; } = string.Empty;

    public string Description =>
        ActionType is not null ? $"{ActionType}: [{Key}] ({IntervalMinMs}ms-{IntervalMaxMs}ms)" : "";

    public int? PositionX { get; init; }
    public int? PositionY { get; init; }
    public int? DispersionPx { get; init; }
    public int? IntervalMinMs { get; init; }
    public int? IntervalMaxMs { get; init; }
}
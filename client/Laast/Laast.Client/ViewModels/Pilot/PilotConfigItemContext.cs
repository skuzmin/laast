using System;
using System.Threading.Tasks;
using Avalonia;

namespace Laast.Client.ViewModels.Pilot;

public record PilotConfigItemContext(
    Func<Task<PixelPoint?>> SelectClickPosition,
    Action ExpandedChanged,
    Func<PilotConfigItemViewModel, Task> RemoveAction
);
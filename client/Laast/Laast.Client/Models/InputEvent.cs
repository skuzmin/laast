using Laast.Client.Enums;

namespace Laast.Client.Models;

public readonly record struct InputEvent(InputKind Kind, int Code, bool IsDown);
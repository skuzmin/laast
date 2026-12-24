using System;

namespace Laast.Client.Enums;

[Flags]
public enum HotkeyModifiers
{
    Alt = 1,
    Control = 2,
    Shift = 4,
    Meta = 8
}
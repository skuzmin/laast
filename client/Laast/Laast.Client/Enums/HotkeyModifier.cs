using System;

namespace Laast.Client.Enums;

[Flags]
public enum HotkeyModifiers : uint
{
    Alt = 0x1,
    Control = 0x2,
    Shift = 0x4,
    Win = 0x8
}
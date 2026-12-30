using System.Collections.Generic;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.ProtocolGenerator.Generated;

namespace Laast.Client.ViewModels.Pilot;

public static class PilotOptions
{
    public static IReadOnlyList<ActionTypeOption> ActionTypes { get; } =
    [
        new(PilotActionType.Keyboard, "Keyboard", "keyboard.png"),
        new(PilotActionType.Mouse, "Mouse", "mouse.png"),
    ];

    public static IReadOnlyList<Item> MouseButtons { get; } =
    [
        new(LaastProtocol.MouseButtons.BTN_LEFT, "LMB (Left Mouse Button)"),
        new(LaastProtocol.MouseButtons.BTN_RIGHT, "RMB (Right Mouse Button)"),
        new(LaastProtocol.MouseButtons.BTN_MIDDLE, "MMB (Middle Mouse Button)"),
        new(LaastProtocol.MouseButtons.BTN_FORWARD, "M4 (Mouse Forward Button)"),
        new(LaastProtocol.MouseButtons.BTN_BACK, "M5 (Mouse Back Button)"),
    ];

    public static IReadOnlyList<string> KeyboardKeys => LaastProtocol.KeyboardKeysList;
}
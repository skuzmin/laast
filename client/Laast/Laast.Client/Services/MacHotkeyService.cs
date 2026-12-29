using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Laast.Client.Enums;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("macos")]
public sealed partial class MacHotkeyService(ILogger logger) : IHotkeyService
{
    [LibraryImport(Carbon)]
    private static partial IntPtr GetApplicationEventTarget();

    [LibraryImport(Carbon)]
    private static partial int InstallEventHandler(IntPtr target, EventHandlerProc handler,
        nuint numTypes, ref EventTypeSpec types, IntPtr userData, out IntPtr handlerRef);

    [LibraryImport(Carbon)]
    private static partial int RemoveEventHandler(IntPtr handlerRef);

    [LibraryImport(Carbon)]
    private static partial int GetEventParameter(IntPtr evt, uint name, uint type,
        IntPtr actualType, nuint bufferSize, IntPtr actualSize, out EventHotKeyId data);

    [LibraryImport(Carbon)]
    private static partial int RegisterEventHotKey(uint keyCode, uint modifiers,
        EventHotKeyId id, IntPtr target, uint options, out IntPtr hotKeyRef);

    [LibraryImport(Carbon)]
    private static partial int UnregisterEventHotKey(IntPtr hotKeyRef);

    private const string Carbon = "/System/Library/Frameworks/Carbon.framework/Carbon";

    private delegate int EventHandlerProc(IntPtr nextHandler, IntPtr evt, IntPtr userData);

    [StructLayout(LayoutKind.Sequential)]
    private struct EventTypeSpec
    {
        public uint EventClass;
        public uint EventKind;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct EventHotKeyId
    {
        public uint Signature;
        public uint Id;
    }

    private const uint EventClassKeyboard = 0x6B657962;
    private const uint EventHotKeyPressed = 5;
    private const uint ParamDirectObject = 0x2D2D2D2D;
    private const uint TypeHotKeyId = 0x686B6964;
    private const uint AppSignature = 0x4C415354;
    private const int EventNotHandled = -9874;

    private readonly Dictionary<uint, Action> _actions = new();
    private readonly List<IntPtr> _hotKeys = new();
    private EventHandlerProc? _handler;
    private IntPtr _handlerRef;
    private uint _nextId;

    public void Register(Window window, HotkeyModifiers mod, HotkeyButton key, Action action)
    {
        if (_handler is null && !InstallHandler())
        {
            return;
        }

        var id = new EventHotKeyId { Signature = AppSignature, Id = ++_nextId };
        var status = RegisterEventHotKey(GetKey(key), GetModifier(mod), id, GetApplicationEventTarget(), 0,
            out var hotKeyRef);

        if (status != 0)
        {
            logger.LogError("HotKeys: registration {Id} failed, error {Error}", id.Id, status);
            return;
        }

        _hotKeys.Add(hotKeyRef);
        _actions[id.Id] = action;
    }

    private static uint GetModifier(HotkeyModifiers mod)
    {
        uint result = 0;
        if (mod.HasFlag(HotkeyModifiers.Meta)) result |= 0x0100;
        if (mod.HasFlag(HotkeyModifiers.Shift)) result |= 0x0200;
        if (mod.HasFlag(HotkeyModifiers.Alt)) result |= 0x0800;
        if (mod.HasFlag(HotkeyModifiers.Control)) result |= 0x1000;
        return result;
    }

    private static uint GetKey(HotkeyButton key) => key switch
    {
        HotkeyButton.F1 => 0x7A,
        HotkeyButton.F2 => 0x78,
        HotkeyButton.F3 => 0x63,
        HotkeyButton.F4 => 0x76,
        HotkeyButton.F12 => 0x6F,
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, null)
    };

    private bool InstallHandler()
    {
        EventHandlerProc handler = OnHotKey;
        var type = new EventTypeSpec { EventClass = EventClassKeyboard, EventKind = EventHotKeyPressed };

        var status = InstallEventHandler(GetApplicationEventTarget(), handler, 1, ref type,
            IntPtr.Zero, out _handlerRef);

        if (status != 0)
        {
            logger.LogError("HotKeys: handler installation failed, error {Error}", status);
            return false;
        }

        _handler = handler;
        return true;
    }

    private int OnHotKey(IntPtr nextHandler, IntPtr evt, IntPtr userData)
    {
        var status = GetEventParameter(evt, ParamDirectObject, TypeHotKeyId, IntPtr.Zero,
            (nuint)Marshal.SizeOf<EventHotKeyId>(), IntPtr.Zero, out var id);

        if (status != 0 || id.Signature != AppSignature || !_actions.TryGetValue(id.Id, out var action))
        {
            return EventNotHandled;
        }

        try
        {
            action();
        }
        catch (Exception e)
        {
            logger.LogError(e, "HotKeys: action failed");
        }

        return 0;
    }

    public void Dispose()
    {
        foreach (var hotKey in _hotKeys)
        {
            _ = UnregisterEventHotKey(hotKey);
        }

        if (_handler is not null)
        {
            _ = RemoveEventHandler(_handlerRef);
            _handler = null;
        }

        _hotKeys.Clear();
        _actions.Clear();
    }
}
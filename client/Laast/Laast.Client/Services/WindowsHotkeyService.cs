using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Laast.Client.Enums;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("windows")]
public sealed partial class WindowsHotkeyService(ILogger logger) : IHotkeyService
{
    #region Win API

    private const uint ModNoRepeat = 0x4000;
    private const uint WmHotkey = 0x0312;

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool UnregisterHotKey(IntPtr hWnd, int id);

    #endregion

    private readonly Dictionary<int, Action> _actions = new();
    private Window? _window;
    private IntPtr _handle;
    private int _nextId;

    public void Register(Window window, HotkeyModifiers mod, HotkeyButton key, Action action)
    {
        if (_window is null)
        {
            if (window.TryGetPlatformHandle() is not { } platformHandle)
            {
                logger.LogError("No window handle");
                return;
            }

            _handle = platformHandle.Handle;
            _window = window;
            Win32Properties.AddWndProcHookCallback(window, WndProc);
        }

        _nextId++;

        if (!RegisterHotKey(_handle, _nextId, GetModifier(mod), GetKey(key)))
        {
            logger.LogError("HotKeys: registration {Id} failed, error {Error}", _nextId, Marshal.GetLastWin32Error());
            return;
        }

        _actions[_nextId] = action;
    }

    private static uint GetModifier(HotkeyModifiers mod)
    {
        var result = ModNoRepeat;
        if (mod.HasFlag(HotkeyModifiers.Meta)) result |= 0x8;
        if (mod.HasFlag(HotkeyModifiers.Shift)) result |= 0x4;
        if (mod.HasFlag(HotkeyModifiers.Alt)) result |= 0x1;
        if (mod.HasFlag(HotkeyModifiers.Control)) result |= 0x2;
        return result;
    }

    private static uint GetKey(HotkeyButton key)
    {
        return key switch
        {
            HotkeyButton.F1 => 0x70,
            HotkeyButton.F2 => 0x71,
            HotkeyButton.F3 => 0x72,
            HotkeyButton.F4 => 0x73,
            HotkeyButton.F12 => 0x7B,
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, null)
        };
    }

    private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg != WmHotkey || !_actions.TryGetValue(wParam.ToInt32(), out var action))
        {
            return IntPtr.Zero;
        }

        action();
        handled = true;

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_window == null)
        {
            return;
        }

        foreach (var id in _actions.Keys)
        {
            _ = UnregisterHotKey(_handle, id);
        }

        Win32Properties.RemoveWndProcHookCallback(_window, WndProc);
        _window = null;
        _actions.Clear();
    }
}
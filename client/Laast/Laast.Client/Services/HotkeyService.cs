using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Laast.Client.Enums;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("windows")]
public sealed class HotkeyService(ILogger logger) : IHotkeyService
{
    private const uint ModNoRepeat = 0x4000;
    private const uint WmHotkey = 0x0312;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private readonly Dictionary<int, Action> _actions = new();
    private Window? _window;
    private IntPtr _handle;
    private int _nextId;

    public void Register(Window window, HotkeyModifiers mod, uint key, Action action)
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

        if (!RegisterHotKey(_handle, _nextId, (uint)mod | ModNoRepeat, key))
        {
            logger.LogError("HotKeys: registration {Id} failed, error {Error}", _nextId, Marshal.GetLastWin32Error());
            return;
        }

        _actions[_nextId] = action;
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
            UnregisterHotKey(_handle, id);
        }

        Win32Properties.RemoveWndProcHookCallback(_window, WndProc);
        _window = null;
        _actions.Clear();
    }
}
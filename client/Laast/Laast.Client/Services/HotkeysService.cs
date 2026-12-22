using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("windows")]
public sealed class HotkeysService : IHotkeysService, IDisposable
{
    private const uint MOD_NOREPEAT = 0x4000;
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint WM_HOTKEY = 0x0312;
    private const int HOTKEY_PILOT = 1;
    private const int HOTKEY_BRIDGE = 2;
    private const int HOTKEY_WINDOWS = 3;
    private const int HOTKEY_COMMANDS = 4;
    private const int HOTKEY_STOP_ALL = 5;
    private const uint KEY_F1 = 0x70;
    private const uint KEY_F2 = 0x71;
    private const uint KEY_F3 = 0x72;
    private const uint KEY_F4 = 0x73;
    private const uint KEY_F12 = 0x7B;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private readonly Dictionary<int, Action> _actions = new();
    private readonly ILogger _logger;
    private Window? _window;
    private IntPtr _handle;

    public HotkeysService(ILogger logger)
    {
        _logger = logger;
    }

    public void Register(Window window)
    {
        if (_window is not null)
        {
            _logger.LogError("Hotkeys registration attempt");
            return;
        }

        if (window.TryGetPlatformHandle() is not { } platformHandle)
        {
            _logger.LogError("No window handle");
            return;
        }

        _handle = platformHandle.Handle;
        _window = window;

        Win32Properties.AddWndProcHookCallback(window, WndProc);

        Add(HOTKEY_PILOT, KEY_F1);
        Add(HOTKEY_BRIDGE, KEY_F2);
        Add(HOTKEY_WINDOWS, KEY_F3);
        Add(HOTKEY_COMMANDS, KEY_F4);
        Add(HOTKEY_STOP_ALL, KEY_F12);
    }

    private void Add(int id, uint key)
    {
        if (!RegisterHotKey(_handle, id, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, key))
        {
            _logger.LogError("HotKeys: registration {Id} failed, error {Error}", id, Marshal.GetLastWin32Error());
        }
    }

    private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg != WM_HOTKEY)
        {
            return IntPtr.Zero;
        }

        switch (wParam.ToInt32())
        {
            case HOTKEY_PILOT:
                _logger.LogInformation("HotKeys: PILOT");
                handled = true;
                break;
            case HOTKEY_BRIDGE:
                _logger.LogInformation("HotKeys: BRIDGE");
                handled = true;
                break;
            case HOTKEY_WINDOWS:
                _logger.LogInformation("HotKeys: WINDOWS");
                handled = true;
                break;
            case HOTKEY_COMMANDS:
                _logger.LogInformation("HotKeys: COMMANDS");
                handled = true;
                break;
            case HOTKEY_STOP_ALL:
                _logger.LogInformation("HotKeys: STOP ALL");
                handled = true;
                break;
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_window == null)
        {
            return;
        }

        UnregisterHotKey(_handle, HOTKEY_PILOT);
        UnregisterHotKey(_handle, HOTKEY_BRIDGE);
        UnregisterHotKey(_handle, HOTKEY_WINDOWS);
        UnregisterHotKey(_handle, HOTKEY_COMMANDS);
        UnregisterHotKey(_handle, HOTKEY_STOP_ALL);
        Win32Properties.RemoveWndProcHookCallback(_window, WndProc);
        _window = null;
    }
}
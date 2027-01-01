using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using Laast.Client.Enums;
using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

[SupportedOSPlatform("windows")]
public partial class WindowsInputHookService : IInputHookService
{
    #region Win API

    [StructLayout(LayoutKind.Sequential)]
    private struct Kbdllhookstruct
    {
        public uint vkCode, scanCode, flags, time;
        public nint dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Msllhookstruct
    {
        public int x, y;
        public uint mouseData, flags, time;
        public nint dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Msg
    {
        public nint hwnd;
        public uint message;
        public nint wParam, lParam;
        public uint time;
        public int x, y;
    }

    [LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
    private static partial nint SetWindowsHookEx(int id, HookProc proc, nint module, uint threadId);

    [LibraryImport("user32.dll")]
    private static partial short GetAsyncKeyState(int vk);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial void UnhookWindowsHookEx(nint hook);

    [LibraryImport("user32.dll")]
    private static partial nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "GetMessageW")]
    private static partial int GetMessage(out Msg msg, nint hwnd, uint min, uint max);

    [LibraryImport("user32.dll", EntryPoint = "PeekMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial void PeekMessage(out Msg msg, nint hwnd, uint min, uint max, uint remove);

    [LibraryImport("user32.dll", EntryPoint = "PostThreadMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial void PostThreadMessage(uint threadId, uint msg, nint wParam, nint lParam);

    [LibraryImport("kernel32.dll")]
    private static partial uint GetCurrentThreadId();

    [LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint GetModuleHandle(string? name);

    private const int WhKeyboardLl = 13, WhMouseLl = 14;
    private const uint WmQuit = 0x0012;
    private const uint LlkhfInjected = 0x10, LlkhfUp = 0x80, LlmhfInjected = 0x01;

    #endregion

    public event Action<InputEvent>? Intercept;

    private delegate nint HookProc(int code, nint wParam, nint lParam);

    private readonly HookProc _keyboardProc, _mouseProc;
    private Thread? _thread;
    private uint _threadId;
    private nint _kbHook, _mouseHook;
    
    private readonly HashSet<uint> _blocked = [];
    private readonly HashSet<int> _blockedButtons = [];
    private volatile bool _captureKeyboard, _captureMouse;
    private readonly ILogger _logger;

    public WindowsInputHookService(ILogger logger)
    {
        _keyboardProc = KeyboardProc;
        _mouseProc = MouseProc;
        _logger = logger;
    }

    public void Start(bool listenKeyboard, bool listenMouse)
    {
        if (_thread is null)
        {
            InstallHooks();
        }

        _captureKeyboard = listenKeyboard;
        _captureMouse = listenMouse;
    }
    
    public void Stop() => _captureKeyboard = _captureMouse = false;

    public void Dispose()
    {
        Stop();
        RemoveHooks();
        Intercept = null;
    }

    private void InstallHooks()
    {
        var ready = new ManualResetEventSlim();
        var error = 0;

        _thread = new Thread(() =>
        {
            _threadId = GetCurrentThreadId();
            PeekMessage(out _, 0, 0, 0, 0);

            var module = GetModuleHandle(null);

            _kbHook = SetWindowsHookEx(WhKeyboardLl, _keyboardProc, module, 0);
            if (_kbHook == 0)
            {
                error = Marshal.GetLastWin32Error();
            }

            _mouseHook = SetWindowsHookEx(WhMouseLl, _mouseProc, module, 0);
            if (_mouseHook == 0)
            {
                error = Marshal.GetLastWin32Error();
            }

            ready.Set();

            if (error == 0)
            {
                while (GetMessage(out _, 0, 0, 0) > 0)
                {
                }
            }

            if (_kbHook != 0)
            {
                UnhookWindowsHookEx(_kbHook);
                _kbHook = 0;
            }

            if (_mouseHook != 0)
            {
                UnhookWindowsHookEx(_mouseHook);
                _mouseHook = 0;
            }
        }) { IsBackground = true };

        _thread.Start();
        if (!ready.Wait(TimeSpan.FromSeconds(5)))
        {
            throw new TimeoutException("Hook thread did not respond within 5 seconds");
        }

        if (error != 0)
        {
            RemoveHooks();
            throw new Win32Exception(error);
        }
    }

    private void RemoveHooks()
    {
        if (_thread is null)
        {
            return;
        }

        if (_thread.IsAlive)
        {
            PostThreadMessage(_threadId, WmQuit, 0, 0);
        }

        _thread.Join();
        _thread = null;
        _blocked.Clear();
        _blockedButtons.Clear();
    }

    private nint KeyboardProc(int code, nint wParam, nint lParam)
    {
        if (code < 0)
        {
            return CallNextHookEx(_kbHook, code, wParam, lParam);
        }

        var e = Marshal.PtrToStructure<Kbdllhookstruct>(lParam);
        _logger.LogTrace(    $"KB vk=0x{e.vkCode:X2} up={(e.flags & LlkhfUp) != 0} injected={(e.flags & LlkhfInjected) != 0} " +
                             $"capture={_captureKeyboard}/{_captureMouse} blocked={_blocked.Contains(e.vkCode)}");
        if ((e.flags & LlkhfInjected) == 0)
        {
            return CallNextHookEx(_kbHook, code, wParam, lParam);
        }

        var isDown = (e.flags & LlkhfUp) == 0;
        if (!isDown)
        {
            if (!_blocked.Remove(e.vkCode))
            {
                return CallNextHookEx(_kbHook, code, wParam, lParam);
            }
        }
        else if (!_blocked.Contains(e.vkCode))
        {
            if (!_captureKeyboard || (GetAsyncKeyState((int)e.vkCode) & 0x8000) != 0)
            {
                return CallNextHookEx(_kbHook, code, wParam, lParam);
            }

            _blocked.Add(e.vkCode);
        }

        Intercept?.Invoke(new InputEvent
        {
            Kind = InputKind.Keyboard,
            Code = (int)e.vkCode,
            IsDown = isDown
        });
        return 1;
    }

    private nint MouseProc(int code, nint wParam, nint lParam)
    {
        if (code < 0)
        {
            return CallNextHookEx(_mouseHook, code, wParam, lParam);
        }

        var e = Marshal.PtrToStructure<Msllhookstruct>(lParam);
        if ((e.flags & LlmhfInjected) == 0)
        {
            return CallNextHookEx(_mouseHook, code, wParam, lParam);
        }

        var button = (int)wParam switch
        {
            0x201 or 0x202 => 1,
            0x204 or 0x205 => 2,
            0x207 or 0x208 => 3,
            0x20B or 0x20C => 3 + (int)(e.mouseData >> 16),
            _ => 0
        };

        if (button == 0)
        {
            return CallNextHookEx(_mouseHook, code, wParam, lParam);
        }

        var isDown = (int)wParam is 0x201 or 0x204 or 0x207 or 0x20B;
        if (isDown && _captureMouse)
        {
            _blockedButtons.Add(button);
        }
        else if (isDown || !_blockedButtons.Remove(button))
        {
            return CallNextHookEx(_mouseHook, code, wParam, lParam);
        }

        Intercept?.Invoke(new InputEvent
        {
            Kind = InputKind.Mouse,
            Code = button,
            IsDown = isDown
        });
        return 1;
    }
}
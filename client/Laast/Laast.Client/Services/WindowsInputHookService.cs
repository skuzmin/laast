using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;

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
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool UnhookWindowsHookEx(nint hook);

    [LibraryImport("user32.dll")]
    private static partial nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "GetMessageW")]
    private static partial int GetMessage(out Msg msg, nint hwnd, uint min, uint max);

    [LibraryImport("user32.dll", EntryPoint = "PeekMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PeekMessage(out Msg msg, nint hwnd, uint min, uint max, uint remove);

    [LibraryImport("user32.dll", EntryPoint = "PostThreadMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostThreadMessage(uint threadId, uint msg, nint wParam, nint lParam);

    [LibraryImport("kernel32.dll")]
    private static partial uint GetCurrentThreadId();

    [LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint GetModuleHandle(string? name);

    private const int WhKeyboardLl = 13, WhMouseLl = 14;
    private const uint WmQuit = 0x0012;
    private const uint LlkhfExtended = 0x01, LlkhfInjected = 0x10, LlkhfUp = 0x80, LlmhfInjected = 0x01;

    #endregion

    public event Action<string>? Logged;

    private delegate nint HookProc(int code, nint wParam, nint lParam);

    private readonly HookProc _keyboardProc, _mouseProc;
    private Thread? _thread;
    private uint _threadId;

    public WindowsInputHookService()
    {
        _keyboardProc = KeyboardProc;
        _mouseProc = MouseProc;
    }

    public void Start()
    {
        if (_thread != null)
        {
            throw new InvalidOperationException("Already started");
        }

        var ready = new ManualResetEventSlim();
        var error = 0;

        _thread = new Thread(() =>
        {
            _threadId = GetCurrentThreadId();
            PeekMessage(out _, 0, 0, 0, 0);

            var module = GetModuleHandle(null);
            var kb = SetWindowsHookEx(WhKeyboardLl, _keyboardProc, module, 0);
            if (kb == 0)
            {
                error = Marshal.GetLastWin32Error();
            }

            var mouse = SetWindowsHookEx(WhMouseLl, _mouseProc, module, 0);
            if (mouse == 0)
            {
                error = Marshal.GetLastWin32Error();
            }

            ready.Set();

            if (kb != 0 && mouse != 0)
            {
                while (GetMessage(out _, 0, 0, 0) > 0)
                {
                }
            }

            if (kb != 0)
            {
                UnhookWindowsHookEx(kb);
            }

            if (mouse != 0)
            {
                UnhookWindowsHookEx(mouse);
            }
        }) { IsBackground = true };

        _thread.Start();
        if (!ready.Wait(TimeSpan.FromSeconds(5)))
        {
            throw new TimeoutException("Hook thread did not respond within 5 seconds");
        }

        if (error != 0)
        {
            throw new Win32Exception(error);
        }
    }

    public void Stop()
    {
        if (_thread is not { IsAlive: true })
        {
            return;
        }

        PostThreadMessage(_threadId, WmQuit, 0, 0);
        _thread.Join();
        _thread = null;
    }

    private nint KeyboardProc(int code, nint wParam, nint lParam)
    {
        if (code < 0)
        {
            return CallNextHookEx(0, code, wParam, lParam);
        }

        var e = Marshal.PtrToStructure<Kbdllhookstruct>(lParam);
        if ((e.flags & LlkhfInjected) != 0)
        {
            Logged?.Invoke(
                $"{DateTime.Now:HH:mm:ss.fff} KEY {((e.flags & LlkhfUp) != 0 ? "UP  " : "DOWN")} " +
                $"vk=0x{e.vkCode:X2} scan=0x{e.scanCode:X2} " +
                $"ext={(e.flags & LlkhfExtended) != 0} extra=0x{e.dwExtraInfo:X}");
        }

        return CallNextHookEx(0, code, wParam, lParam);
    }

    private nint MouseProc(int code, nint wParam, nint lParam)
    {
        if (code < 0)
        {
            return CallNextHookEx(0, code, wParam, lParam);
        }

        var e = Marshal.PtrToStructure<Msllhookstruct>(lParam);
        if ((e.flags & LlmhfInjected) == 0)
        {
            return CallNextHookEx(0, code, wParam, lParam);
        }

        var button = e.mouseData >> 16;
        var name = (int)wParam switch
        {
            0x201 => "LDOWN", 0x202 => "LUP",
            0x204 => "RDOWN", 0x205 => "RUP",
            0x207 => "MDOWN", 0x208 => "MUP",
            0x20B => $"X{button}DOWN", 0x20C => $"X{button}UP",
            _ => null
        };

        if (name != null && (e.flags & LlmhfInjected) != 0)
        {
            Logged?.Invoke(
                $"{DateTime.Now:HH:mm:ss.fff} MOUSE {name} x={e.x} y={e.y} " +
                $"data={button} extra=0x{e.dwExtraInfo:X}");
        }

        return CallNextHookEx(0, code, wParam, lParam);
    }

    public void Dispose()
    {
        Stop();
    }
}
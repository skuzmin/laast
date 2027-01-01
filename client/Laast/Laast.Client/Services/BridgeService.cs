using System;
using System.Threading.Channels;
using System.Threading.Tasks;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.ProtocolGenerator.Generated;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class BridgeService : IBridgeService
{
    private readonly IAppConfigService _appConfigService;
    private readonly ILogger _logger;
    private readonly IInputHookService _inputHookService;
    private readonly IBoardService _boardService;
    private readonly Channel<string> _queue = Channel.CreateUnbounded<string>();
    public bool IsStarted { get; private set; }
    public event Action? StatusChanged;
    public BridgeConfiguration Configuration => _appConfigService.Configuration.BridgeConfiguration;
    private readonly Task _sendTask;

    public BridgeService(
        IAppConfigService appConfigService,
        ILogger logger,
        IInputHookService inputHookService,
        IBoardService boardService)
    {
        _appConfigService = appConfigService;
        _logger = logger;
        _inputHookService = inputHookService;
        _boardService = boardService;
        _sendTask = Task.Run(SendLoop);
        _boardService.StatusChanged += OnBoardStatusChanged;
    }

    public void SaveConfiguration(BridgeConfiguration configuration)
    {
        _appConfigService.Configuration.BridgeConfiguration = configuration;
        _appConfigService.SaveConfig();
        _logger.LogInformation("Bridge configuration has been saved");
    }

    public void Start()
    {
        if (IsStarted)
        {
            return;
        }

        if (_boardService.Status == BoardsStatus.NotFound)
        {
            _boardService.ShowBorderNotFoundMessage();
            return;
        }

        _inputHookService.Intercept += OnIntercept;
        try
        {
            _inputHookService.Start(Configuration.InterceptKeyboardInput, Configuration.InterceptMouseInput);
            _queue.Writer.TryWrite(LaastProtocol.Commands.CMD_RELEASE_ALL);
            SetStatus(true);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Bridge service start error");
            _inputHookService.Intercept -= OnIntercept;
            _inputHookService.Stop();
            return;
        }

        _logger.LogInformation("Bridge service: Start");
    }

    public void Stop()
    {
        if (!IsStarted)
        {
            return;
        }

        _inputHookService.Intercept -= OnIntercept;
        _inputHookService.Stop();
        _queue.Writer.TryWrite(LaastProtocol.Commands.CMD_RELEASE_ALL);
        SetStatus(false);
        _logger.LogInformation("Bridge service: Stop");
    }

    private void OnBoardStatusChanged()
    {
        if (_boardService.Status == BoardsStatus.NotFound)
        {
            Stop();
        }
    }

    private void OnIntercept(InputEvent e)
    {
        var command = ToCommand(e);
        if (command != null)
        {
            _queue.Writer.TryWrite(command);
        }
    }

    private string? ToCommand(InputEvent e)
    {
        var arg = e.IsDown ? LaastProtocol.Commands.ARG_PRESS : LaastProtocol.Commands.ARG_RELEASE;
        switch (e.Kind)
        {
            case InputKind.Mouse:
            {
                var button = GetMouseButtonName(e.Code);
                return button is null ? null : $"{LaastProtocol.Commands.CMD_MOUSE} {button} {arg}";
            }
            case InputKind.Keyboard:
            {
                var key = GetKeyName(e.Code);
                if (key is null)
                {
                    _logger.LogWarning("Intercepted unsupported key, Code: 0x{Code:X2}", e.Code);
                    return null;
                }

                return $"{LaastProtocol.Commands.CMD_KEY} {key} {arg}";
            }
            default:
                return null;
        }
    }

    private async Task SendLoop()
    {
        await foreach (var command in _queue.Reader.ReadAllAsync())
        {
            try
            {
                _boardService.SendCommand(command);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Send to the board failed");
            }
        }
    }

    public void Dispose()
    {
        Stop();
        _queue.Writer.TryComplete();
        _sendTask.Wait(TimeSpan.FromSeconds(1));
    }

    private void SetStatus(bool status)
    {
        IsStarted = status;
        StatusChanged?.Invoke();
    }

    private static string? GetKeyName(int vk) => vk switch
    {
        >= 0x41 and <= 0x5A or >= 0x30 and <= 0x39 => ((char)vk).ToString(),
        >= 0x70 and <= 0x7B => $"F{vk - 0x6F}",
        0x0D => LaastProtocol.KeyboardKeys.KEY_ENTER,
        0x1B => LaastProtocol.KeyboardKeys.KEY_ESC,
        0x20 => LaastProtocol.KeyboardKeys.KEY_SPACE,
        0x09 => LaastProtocol.KeyboardKeys.KEY_TAB,
        0x08 => LaastProtocol.KeyboardKeys.KEY_BACKSPACE,
        0x2E => LaastProtocol.KeyboardKeys.KEY_DELETE,
        0x2D => LaastProtocol.KeyboardKeys.KEY_INSERT,
        0x24 => LaastProtocol.KeyboardKeys.KEY_HOME,
        0x23 => LaastProtocol.KeyboardKeys.KEY_END,
        0x21 => LaastProtocol.KeyboardKeys.KEY_PAGEUP,
        0x22 => LaastProtocol.KeyboardKeys.KEY_PAGEDOWN,
        0x26 => LaastProtocol.KeyboardKeys.KEY_UP,
        0x28 => LaastProtocol.KeyboardKeys.KEY_DOWN,
        0x25 => LaastProtocol.KeyboardKeys.KEY_LEFT,
        0x27 => LaastProtocol.KeyboardKeys.KEY_RIGHT,
        0x11 or 0xA2 or 0xA3 => LaastProtocol.KeyboardKeys.KEY_CTRL,
        0x10 or 0xA0 or 0xA1 => LaastProtocol.KeyboardKeys.KEY_SHIFT,
        0x12 or 0xA4 or 0xA5 => LaastProtocol.KeyboardKeys.KEY_ALT,
        0x5B or 0x5C => LaastProtocol.KeyboardKeys.KEY_WIN,
        _ => null
    };

    private static string? GetMouseButtonName(int button) => button switch
    {
        1 => LaastProtocol.MouseButtons.BTN_LEFT,
        2 => LaastProtocol.MouseButtons.BTN_RIGHT,
        3 => LaastProtocol.MouseButtons.BTN_MIDDLE,
        4 => LaastProtocol.MouseButtons.BTN_BACK,
        5 => LaastProtocol.MouseButtons.BTN_FORWARD,
        _ => null
    };
}
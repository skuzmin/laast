using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Laast.Client.Enums;
using Laast.Client.Models;
using Laast.ProtocolGenerator.Generated;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class BoardService : IBoardService
{
    public BoardsStatus Status { get; private set; } = BoardsStatus.NotFound;
    public event Action? StatusChanged;
    public string Port => _serialPort?.PortName ?? "N/A";
    public string FirmwareVersion { get; private set; } = "N/A";
    private volatile SerialPort? _serialPort;
    private readonly ILogger _logger;
    private readonly IConfirmationDialogService _confirmationDialogService;
    private readonly CancellationTokenSource _cts = new();

    public BoardService(ILogger logger, IConfirmationDialogService confirmationDialogService)
    {
        _logger = logger;
        _confirmationDialogService = confirmationDialogService;
    }

    public void InitBoard()
    {
        _logger.LogInformation("Board Init");
        if (!TryFindAndConnect())
        {
            ShowBorderNotFoundMessage();
        }
    }

    public void ShowBorderNotFoundMessage()
    {
        _confirmationDialogService.ConfirmAsync(new ConfirmationDialogConfig
        {
            Title = "Board not detected",
            Message = "Connect the board to the PC",
            SubMessage = "After that: [Settings] => [Find and Connect]",
            CancelButtonText = "OK"
        });
    }

    public bool TryFindAndConnect()
    {
        var ports = GetPorts();
        foreach (var p in ports)
        {
            SerialPort? port = null;
            try
            {
                _logger.LogInformation("Connect to the port: {Port}", p);
                port = Connect(p);
                if (IsReplyValid(port.ReadLine()))
                {
                    _serialPort = port;
                    Status = BoardsStatus.Connected;
                    StatusChanged?.Invoke();
                    _ = Task.Run(() => PortsWatcher(_serialPort, _cts.Token));
                    FirmwareVersion = GetFirmwareVersion();
                    _logger.LogInformation("Success, connected to the port: {Port}", p);
                    return true;
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error connection to the port: {Port}", p);
            }

            port?.Dispose();
        }

        return false;
    }

    public void SendCommand(string command)
    {
        if (_serialPort is null)
        {
            _logger.LogError("Send command error: Serial port is NULL");
            return;
        }

        _serialPort.DiscardInBuffer();
        _serialPort.WriteLine(command);
        var response = _serialPort.ReadLine().Trim();
        if (response != "OK")
        {
            _logger.LogError("Firmware reject command: {C}, Response: {R}", command, response);
        }
    }

    private static SerialPort Connect(string portName)
    {
        var port = new SerialPort(portName, 115200)
        {
            NewLine = "\n",
            ReadTimeout = 500,
            WriteTimeout = 500
        };

        try
        {
            port.DtrEnable = true;
            port.Open();
            port.DiscardInBuffer();
            port.WriteLine(LaastProtocol.Commands.CMD_HELLO);
            return port;
        }
        catch
        {
            port.Dispose();
            throw;
        }
    }

    private bool IsReplyValid(string reply)
    {
        if (string.IsNullOrEmpty(reply))
        {
            _logger.LogError("Board reply is empty");
            return false;
        }

        var parts = reply.Split(" ");
        if (parts.Length != 3)
        {
            _logger.LogError("Board reply has wrong structure");
            return false;
        }

        if (parts[0] != LaastProtocol.Commands.CMD_HELLO || parts[1] != Constants.AppConnectionName)
        {
            _logger.LogError("Board reply is wrong");
            return false;
        }

        if (parts[2] != LaastProtocol.Commands.PROTOCOL_VERSION)
        {
            _logger.LogError("Protocol version mismatch");
            return false;
        }

        return true;
    }

    private static List<string> GetPorts()
    {
        var ports = SerialPort.GetPortNames();
        if (OperatingSystem.IsWindows())
        {
            return [.. ports];
        }

        return [.. ports.Where(p => !p.Contains("/tty.") && (p.Contains("usbmodem") || p.Contains("ttyACM")))];
    }

    private async Task PortsWatcher(SerialPort port, CancellationToken ct)
    {
        _logger.LogInformation("Start Port Watcher");
        try
        {
            while (!ct.IsCancellationRequested)
            {
                if (!IsPortAlive(port))
                {
                    Status = BoardsStatus.NotFound;
                    try
                    {
                        port.Dispose();
                    }
                    catch (Exception e)
                    {
                        _logger.LogWarning(e, "Port dispose failed (device likely unplugged)");
                    }

                    if (ReferenceEquals(port, _serialPort))
                    {
                        _serialPort = null;
                    }

                    StatusChanged?.Invoke();
                    FirmwareVersion = "N/A";
                    return;
                }

                await Task.Delay(500, ct);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Port Watcher has been stopped");
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Port Watcher error");
        }
    }

    private static bool IsPortAlive(SerialPort port)
    {
        try
        {
            if (!port.IsOpen)
            {
                return false;
            }

            _ = port.BytesToRead;

            return OperatingSystem.IsWindows() ||
                   SerialPort.GetPortNames().Contains(port.PortName, StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private string GetFirmwareVersion()
    {
        if (_serialPort is null)
        {
            _logger.LogError("Get version error: Serial port is NULL");
            return "N/A";
        }

        _serialPort.DiscardInBuffer();
        _serialPort.WriteLine(LaastProtocol.Commands.CMD_VERSION);
        return _serialPort.ReadLine().Trim();
    }

    public void Dispose()
    {
        _cts.Cancel();
        try
        {
            _serialPort?.Dispose();
        }
        finally
        {
            _serialPort = null;
        }

        _cts.Dispose();
    }
}
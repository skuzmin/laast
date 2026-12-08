using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Laast.Client.Enums;
using Laast.ProtocolGenerator.Generated;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class BoardService : IBoardService, IDisposable
{
    public BoardsStatus Status { get; private set; } = BoardsStatus.NotFound;
    public event Action? StatusChanged;
    public string Port => _serialPort is null ? "N/A" : _serialPort.PortName;
    private volatile SerialPort? _serialPort;
    private readonly ILogger _logger;
    private readonly CancellationTokenSource _cts = new();

    public BoardService(ILogger logger)
    {
        _logger = logger;
        FindAndConnect();
    }

    public void FindAndConnect()
    {
        var ports = GetPorts();

        foreach (var p in ports)
        {
            Console.WriteLine($"Detected port: {p}");
            try
            {
                var port = Connect(p);
                if (IsReplyValid(port.ReadLine()))
                {
                    _serialPort = port;
                    Status = BoardsStatus.Connected;
                    StatusChanged?.Invoke();
                    _ = Task.Run(() => PortsWatcher(_serialPort, _cts.Token));
                    return;
                }

                port.Dispose();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }

    public void SendCommand()
    {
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
            return false;
        }

        var parts = reply.Split(" ");
        if (parts.Length != 3)
        {
            return false;
        }

        if (parts[0] != LaastProtocol.Commands.CMD_HELLO || parts[1] != Constants.AppConnectionName)
        {
            return false;
        }

        if (parts[2] != LaastProtocol.Commands.PROTOCOL_VERSION)
        {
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
        try
        {
            while (!ct.IsCancellationRequested)
            {
                if (!SerialPort.GetPortNames().Contains(port.PortName, StringComparer.OrdinalIgnoreCase))
                {
                    Status = BoardsStatus.NotFound;
                    try
                    {
                        port.Dispose();
                    }
                    catch
                    {
                    }

                    if (ReferenceEquals(port, _serialPort))
                    {
                        _serialPort = null;
                    }

                    StatusChanged?.Invoke();
                    return;
                }

                await Task.Delay(500, ct);
            }
        }
        catch
        {
        }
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
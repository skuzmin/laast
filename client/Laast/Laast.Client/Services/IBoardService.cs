using System;
using Laast.Client.Enums;

namespace Laast.Client.Services;

public interface IBoardService : IDisposable
{
    BoardsStatus Status { get; }
    string Port { get; }
    string FirmwareVersion { get; }
    event Action? StatusChanged;
    bool TryFindAndConnect();
    void InitBoard();
    void ShowBorderNotFoundMessage();
    void SendCommand(string command);
}
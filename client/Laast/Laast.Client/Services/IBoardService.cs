using System;
using Laast.Client.Enums;

namespace Laast.Client.Services;

public interface IBoardService
{
    BoardsStatus Status { get; }
    string Port { get; }
    event Action? StatusChanged;
    bool TryFindAndConnect();
    void InitBoard();
    void SendCommand();
}
using System;

namespace Laast.Client.Services;

public interface IInputHookService : IDisposable
{
    event Action<string>? Logged;
    void Start();
    void Stop();
}
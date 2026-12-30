using System;
using Laast.Client.Models;

namespace Laast.Client.Services;

public interface IInputHookService : IDisposable
{
    event Action<InputEvent>? Intercept;
    void Start(bool listenKeyboard, bool listenMouse);
    void Stop();
}
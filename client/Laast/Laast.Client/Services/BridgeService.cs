using System.Threading.Channels;
using System.Threading.Tasks;
using Laast.Client.Models;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Services;

public class BridgeService : IBridgeService
{
    private readonly IAppConfigService _appConfigService;
    private readonly ILogger _logger;
    private readonly IInputHookService _inputHookService;
    public BridgeConfiguration Configuration => _appConfigService.Configuration.BridgeConfiguration;
    private readonly Channel<string> _lines = Channel.CreateUnbounded<string>();

    public BridgeService(IAppConfigService appConfigService, ILogger logger, IInputHookService inputHookService)
    {
        _appConfigService = appConfigService;
        _logger = logger;
        _inputHookService = inputHookService;
        _inputHookService.Start();
        _inputHookService.Logged += OnLogged;

        _ = Task.Run(async () =>
        {
            await foreach (var line in _lines.Reader.ReadAllAsync())
            {
                _logger.LogInformation("{Line}", line);
            }
        });
    }

    public void SaveConfiguration(BridgeConfiguration configuration)
    {
        _appConfigService.Configuration.BridgeConfiguration = configuration;
        _appConfigService.SaveConfig();
        _logger.LogInformation("Bridge configuration has been saved");
    }

    private void OnLogged(string line) => _lines.Writer.TryWrite(line);

    public void Dispose()
    {
        _inputHookService.Logged -= OnLogged;
        _lines.Writer.TryComplete();
    }
}
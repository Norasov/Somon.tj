using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundServices;

public class StartupLoggerService(ILogger<StartupLoggerService> logger) : IHostedService
{
    private readonly ILogger<StartupLoggerService> _logger = logger;
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Somon.tj запущен в {Time}", DateTime.Now);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Somon.tj останавливается");
        return Task.CompletedTask;
    }
}
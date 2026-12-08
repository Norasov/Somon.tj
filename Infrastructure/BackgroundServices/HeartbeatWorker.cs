using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundServices;

public class HeartbeatWorker(ILogger<HeartbeatWorker> logger) : BackgroundService
{
    private readonly ILogger<HeartbeatWorker> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var count = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            count++;
            _logger.LogInformation("Somon.tj работает. Проверка №{Count} в {Time}", count, DateTime.Now);

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
}
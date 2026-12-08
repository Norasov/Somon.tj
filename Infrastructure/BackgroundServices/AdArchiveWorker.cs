using Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundServices;

public class AdArchivedWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<AdArchivedWorker> logger):BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<AdArchivedWorker> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var adService = scope.ServiceProvider.GetRequiredService<IAdService>();
            
                var archived = await adService.ArchiveExpiredAdsAsync(stoppingToken);
                _logger.LogInformation("Архивировано старых объявлений: {Count}", archived);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при архивации объявлений");
            }
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
using Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.Jobs;

public class AdArchiveJob(
    IAdService adService,
    ILogger<AdArchiveJob> logger) : IJob
{
    private readonly IAdService _adService = adService;
    private readonly ILogger<AdArchiveJob> _logger = logger;
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        var archived = await _adService.ArchiveExpiredAdsAsync(cancellationToken);
        _logger.LogInformation("Quartz: архивировано старых объявлений: {Count}", archived);
    }
}
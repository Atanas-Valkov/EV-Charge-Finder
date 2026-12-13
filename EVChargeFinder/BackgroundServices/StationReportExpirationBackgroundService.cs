
namespace EVChargeFinder.BackgroundServices
{
    using Data;
    using Data.DbModels.Enums;
    using Microsoft.EntityFrameworkCore;

    public class StationReportExpirationBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<StationReportExpirationBackgroundService> _logger;

        public StationReportExpirationBackgroundService( IServiceScopeFactory scopeFactory,
            ILogger<StationReportExpirationBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync( CancellationToken stoppingToken)
        {
            using PeriodicTimer timer = new PeriodicTimer( TimeSpan.FromMinutes(1));

            try
            {
                await RunExpirationCheckAsync(stoppingToken);

                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await RunExpirationCheckAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation( "Station report expiration service stopped.");
            }
        }

        private async Task RunExpirationCheckAsync(
            CancellationToken cancellationToken)
        {
            try
            {
                await ExpireReportsAsync(cancellationToken);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError( exception, "An error occurred while expiring station reports.");
            }
        }

        private async Task ExpireReportsAsync( CancellationToken cancellationToken)
        {
            await using AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();

            ApplicationDbContext dbContext = scope.ServiceProvider .GetRequiredService<ApplicationDbContext>();
            DateTime utcNow = DateTime.UtcNow;

            int expiredReportsCount = await dbContext.StationReports
                .Where(report =>
                    report.Status == ReportStatus.Active &&
                    report.ExpiresAt.HasValue &&
                    report.ExpiresAt.Value <= utcNow)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(
                            report => report.Status,
                            ReportStatus.Expired)
                        .SetProperty(
                            report => report.UpdatedAt,
                            utcNow),
                    cancellationToken);

            if (expiredReportsCount > 0)
            {
                _logger.LogInformation( "Expired {Count} station reports.", expiredReportsCount);
            }
        }
    }
}

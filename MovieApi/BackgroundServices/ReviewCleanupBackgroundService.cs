using MovieService.Contracts;

namespace MovieApi.BackgroundServices
{
    public class ReviewCleanupBackgroundService
         : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ILogger<ReviewCleanupBackgroundService>
            _logger;

        public ReviewCleanupBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<ReviewCleanupBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(
                TimeSpan.FromMinutes(10));

            try
            {
                while (await timer.WaitForNextTickAsync(
                    stoppingToken))
                {
                    try
                    {
                        using var scope =
                            _scopeFactory.CreateScope();

                        var cleanupService = scope.ServiceProvider
                            .GetRequiredService<IReviewCleanupService>();

                        var removedCount =
                            await cleanupService.CleanupAsync(
                                stoppingToken);

                        _logger.LogInformation(
                            "Review cleanup completed. " +
                            "{RemovedCount} reviews removed.",
                            removedCount);
                    }
                    catch (OperationCanceledException)
                        when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Review cleanup failed.");
                    }
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                // Normal shutdown
            }
        }
    }
}

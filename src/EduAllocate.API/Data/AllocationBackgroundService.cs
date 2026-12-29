namespace EduAllocate.API.Data;

/// <summary>Checks periodically whether the allocation is due.</summary>
public sealed partial class AllocationBackgroundService(
    IServiceScopeFactory scopeFactory, ILogger<AllocationBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        do
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<AllocationRunner>().RunIfDueAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // Nothing was saved, so the next tick tries again. An unhandled exception would stop the API.
                LogFailed(logger, exception);
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Allocation failed.")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}

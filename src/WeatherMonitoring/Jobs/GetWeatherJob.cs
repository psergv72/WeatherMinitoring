using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Quartz;
using Weather.Domain;
using WeatherMonitoring.Database;
using WeatherMonitoring.Models;

namespace WeatherMonitoring.Jobs;

[DisallowConcurrentExecution]
public abstract class GetWeatherJob<TJobSettings> : IJob
    where TJobSettings: WeatherJobSettings
{
    protected readonly AppSettings AppSettings;
    protected readonly TJobSettings JobSettings;
    protected readonly WeatherDatabaseContext Database;
    protected readonly ILogger Logger;

    private readonly SemaphoreSlim _semaphore = new(1, 1);

    protected abstract string JobName { get; }

    protected GetWeatherJob(
        AppSettings appSettings,
        TJobSettings jobSettings,
        WeatherDatabaseContext database,
        ILogger logger)
    {
        AppSettings = appSettings;
        JobSettings = jobSettings;
        Database = database;
        Logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await _semaphore.WaitAsync();

        try
        {
            await ExecuteInternal(context.CancellationToken);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task ExecuteInternal(CancellationToken cancellationToken)
    {
        foreach (var point in AppSettings.Points)
        {
            try
            {
                Logger.LogInformation($"{JobName}. {point}");
                var stopwatch = Stopwatch.StartNew();

                await GetWeatherAsync(point, cancellationToken);

                stopwatch.Stop();
                Logger.LogInformation($"{JobName} завершился успешно. Elapsed: {stopwatch.Elapsed}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"{JobName} завершился с ошибкой. {ex.Message}");
            }

            await Task.Delay(TimeSpan.FromSeconds(JobSettings.PointsIntervalInSeconds));
        }
    }

    protected abstract Task GetWeatherAsync(Point point, CancellationToken cancellationToken);
}
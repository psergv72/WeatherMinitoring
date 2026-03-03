using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using Weather.Domain;
using Weather.Import;
using WeatherMonitoring.Database;
using WeatherMonitoring.Database.Mappings;
using WeatherMonitoring.Models;

namespace WeatherMonitoring.Jobs;

[DisallowConcurrentExecution]
public class GetForecastWeatherJob : GetWeatherJob<GetForecastWeatherJobSettings>
{
    private readonly IForecastWeatherClient _client;

    protected override string JobName => "Запрос прогноза погоды";

    public GetForecastWeatherJob(
        IForecastWeatherClient client,
        IOptions<AppSettings> appSettings,
        IOptions<GetForecastWeatherJobSettings> jobSettings,
        WeatherDatabaseContext database,
        ILogger<GetForecastWeatherJob> logger)
        : base(appSettings.Value, jobSettings.Value, database, logger)
    {
        _client = client;
    }

    protected override async Task GetWeatherAsync(Point point, CancellationToken cancellationToken)
    {
        var weather = await _client.GetForecastWeatherAsync(point, cancellationToken);
        if (weather != null)
        {
            var entity = weather.ToEntity();

            if (entity.Point != null)
            {
                var entityPoint = await Database.Points.FirstOrDefaultAsync(
                    it =>
                        it.Latitude == entity.Point.Latitude &&
                        it.Longitude == entity.Point.Longitude,
                    cancellationToken);

                if (entityPoint != null)
                {
                    entityPoint.Name = entity.Point.Name ?? entityPoint.Name;
                    entity.Point = entityPoint;
                }
            }

            Database.WeatherForecasts.Add(entity);
            await Database.SaveChangesAsync(cancellationToken);
        }
    }
}
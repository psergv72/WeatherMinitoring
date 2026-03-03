using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Weather.Domain;
using Weather.Import;
using WeatherMonitoring.Database;
using WeatherMonitoring.Models;

namespace WeatherMonitoring.Jobs;

public class GetCurrentWeatherJob : GetWeatherJob<GetCurrentWeatherJobSettings>
{
    private readonly ICurrentWeatherClient _client;

    protected override string JobName => "Запрос текущей погоды";

    public GetCurrentWeatherJob(
        ICurrentWeatherClient client,
        IOptions<AppSettings> appSettings,
        IOptions<GetCurrentWeatherJobSettings> jobSettings,
        WeatherDatabaseContext database,
        ILogger<GetCurrentWeatherJob> logger)
        : base(appSettings.Value, jobSettings.Value, database, logger)
    {
        _client = client;
    }

    protected override async Task GetWeatherAsync(Point point, CancellationToken cancellationToken)
    {
        var weather = await _client.GetCurrentWeatherAsync(point, cancellationToken);
    }
}
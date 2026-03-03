using Weather.Domain;
using Weather.Import.MetWeather.Mappings;

namespace Weather.Import.MetWeather;

public partial class MetWeatherClient : ICurrentWeatherClient, IForecastWeatherClient
{
    public async Task<CurrentWeather?> GetCurrentWeatherAsync(Point point, CancellationToken cancellationToken)
    {
        var weather = await CompleteAsync((int?)point.Altitude, point.Latitude, point.Longitude, cancellationToken);
        return weather?.ToCurrentWeather();
    }

    public async Task<WeatherForecast?> GetForecastWeatherAsync(Point point, CancellationToken cancellationToken)
    {
        var weather = await CompleteAsync((int?)point.Altitude, point.Latitude, point.Longitude, cancellationToken);
        return weather?.ToWeatherForecast();
    }
}
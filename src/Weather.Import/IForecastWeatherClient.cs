using Weather.Domain;

namespace Weather.Import;

public interface IForecastWeatherClient
{
    Task<WeatherForecast?> GetForecastWeatherAsync(Point point, CancellationToken cancellationToken);
}
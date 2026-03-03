using Weather.Domain;

namespace Weather.Import;

public interface ICurrentWeatherClient
{
    Task<CurrentWeather?> GetCurrentWeatherAsync(Point point, CancellationToken cancellationToken);
}
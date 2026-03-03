using Weather.Domain;
using Weather.Import.OpenWeatherMap.Dto.ForecastWeather;
using Weather.Extensions;

namespace Weather.Import.OpenWeatherMap.Mappings;

public static class OpenWeatherMapWeatherForecastMapper
{
    public static WeatherForecast ToWeatherForecast(this OpenWeatherMapWeatherForecast weatherForecast)
    {
        var items = weatherForecast.List
            .ToDictionary(
                it => it.Dt.UnixTimeStampToDateTime(),
                it => new WeatherForecastItem
                {
                    Temperature = it.Main?.Temp,
                    FeelsTemperature = it.Main?.FeelsLike,
                    Humidity = it.Main?.Humidity,
                    PressureSeaLevel = it.Main?.SeaLevel,
                    PressureGroundLevel = it.Main?.GrndLevel,
                    Clouds = it.Clouds?.All,

                    WindSpeed = it.Wind?.Speed,
                    WindDirectionDeg = it.Wind?.Deg,
                    WindGust = it.Wind?.Gust
                });

        var result = new WeatherForecast
        {
            DateTime = DateTime.UtcNow,
            Source = WeatherSource.OpenWeatherMap,
            Point = new Point(
                weatherForecast.City.Name,
                weatherForecast.City.Coord.Lat,
                weatherForecast.City.Coord.Lon)
            {
                PointInfo = new PointInfo
                {
                    Country = weatherForecast.City.Country,
                    Population = weatherForecast.City.Population,
                    TimeZone = weatherForecast.City.Timezone.UnixTimeStampToDateTime().ToUniversalTime().TimeOfDay,
                    SunriseDateTime = weatherForecast.City.Sunrise.UnixTimeStampToDateTime(),
                    SunsetDateTime = weatherForecast.City.Sunset.UnixTimeStampToDateTime()
                }
            },
            Items = items
        };

        return result;
    }
}

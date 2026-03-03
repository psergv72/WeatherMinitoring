using Weather.Domain;

namespace Weather.Import.MetWeather.Mappings;

public static class MetWeatherWeatherForecastMapper
{
    public static WeatherForecast ToWeatherForecast(this METJSONForecast weatherForecast)
    {
        var items = weatherForecast.Properties.Timeseries
            .ToDictionary(
                it => DateTime.Parse(it.Time).ToUniversalTime(),
                it => new WeatherForecastItem
                {
                    Temperature = (float?)it.Data.Instant.Details.Air_temperature,
                    FeelsTemperature = null,
                    Humidity = (float?)it.Data.Instant.Details.Relative_humidity,
                    PressureSeaLevel = (float?)it.Data.Instant.Details.Air_pressure_at_sea_level,
                    PressureGroundLevel = null,
                    Clouds = (float?)it.Data.Instant.Details.Cloud_area_fraction,

                    WindSpeed = (float?)it.Data.Instant.Details.Wind_speed,
                    WindDirectionDeg = (float?)it.Data.Instant.Details.Wind_from_direction,
                    WindGust = (float?)it.Data.Instant.Details.Wind_speed_of_gust
                });

        var coordinates = weatherForecast.Geometry.Coordinates.ToArray();
        var result = new WeatherForecast
        {
            DateTime = DateTime.UtcNow,
            Source = WeatherSource.MetWeather,
            Point = new Point(
                null,
                (float)coordinates[1],
                (float)coordinates[0],
                (float)coordinates[2]),
            Items = items
        };

        return result;
    }
}

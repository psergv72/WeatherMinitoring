using Weather.Domain;

namespace Weather.Import.MetWeather.Mappings;

public static class MetWeatherCurrentWeatherMapper
{
    public static CurrentWeather ToCurrentWeather(this METJSONForecast currentWeather)
    {
        return new CurrentWeather();
    }
}
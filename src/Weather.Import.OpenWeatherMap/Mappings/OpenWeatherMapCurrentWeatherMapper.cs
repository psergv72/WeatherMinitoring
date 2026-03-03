using Weather.Domain;
using Weather.Import.OpenWeatherMap.Dto.CurrentWeather;

namespace Weather.Import.OpenWeatherMap.Mappings;

public static class OpenWeatherMapCurrentWeatherMapper
{
    public static CurrentWeather ToCurrentWeather(this OpenWeatherMapCurrentWeather currentWeather)
    {
        return new CurrentWeather();
    }
}

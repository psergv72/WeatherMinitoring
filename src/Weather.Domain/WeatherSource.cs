namespace Weather.Domain;

/// <summary>
/// Источник информации о погоде.
/// </summary>
public enum WeatherSource
{
    /// <summary>
    /// OpenWeather.
    /// API: https://openweathermap.org/api
    /// </summary>
    OpenWeatherMap = 1,

    /// <summary>
    /// MET Weather.
    /// API: https://api.met.no/weatherapi/
    /// </summary>
    MetWeather = 2
}
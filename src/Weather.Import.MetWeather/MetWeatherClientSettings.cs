namespace Weather.Import.MetWeather;

/// <summary>
/// Настройки сервиса погоды MET Weather.
/// </summary>
public class MetWeatherClientSettings : WeatherClientSettings
{
    /// <summary>
    /// Строка идентификации UserAgent-а.
    /// Правила выбора корректного значения описаны здесь: https://api.met.no/doc/TermsOfService
    /// </summary>
    public string UserAgent { get; set; }
}
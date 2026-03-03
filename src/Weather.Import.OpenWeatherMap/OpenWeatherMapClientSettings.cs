namespace Weather.Import.OpenWeatherMap;

/// <summary>
/// Настройки сервиса погоды OpenWeatherMap.
/// </summary>
public class OpenWeatherMapClientSettings : WeatherClientSettings
{
    /// <summary>
    /// Ключ идентификации приложения.
    /// Ключ выдается на странице https://home.openweathermap.org/api_keys в личном кабинете пользователя.
    /// </summary>
    public string? AppId { get; set; } = null;

    /// <summary>
    /// Единицы измерения.
    /// </summary>
    public Units? Units { get; set; } = null;

    /// <summary>
    /// Язык, на котором должны возвращаться результаты.
    /// </summary>
    public Language? Language { get; set; } = null;
}
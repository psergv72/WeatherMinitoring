namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Тип погоды.
/// </summary>
public enum WeatherEnum
{
    /// <summary>
    /// Не удалось определить тип погоды.
    /// </summary>
    Unknown,

    /// <summary>
    /// Ясно.
    /// </summary>
    Clear,

    /// <summary>
    /// Дождь.
    /// </summary>
    Rain,

    /// <summary>
    /// Снег.
    /// </summary>
    Show,

    /// <summary>
    /// Облачно.
    /// </summary>
    Clouds
}
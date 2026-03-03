namespace Weather.Import.OpenWeatherMap.Dto.ForecastWeather;

/// <summary>
/// Дополнительные показатели.
/// </summary>
public class Sys
{
    /// <summary>
    /// Часть дня (n - ночь, d - день)
    /// </summary>
    public string Pod { get; set; }
}
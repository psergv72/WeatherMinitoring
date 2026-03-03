namespace Weather.Domain;

/// <summary>
/// Прогноз погоды.
/// </summary>
public class WeatherForecast
{
    /// <summary>
    /// Дата и время, когда получен прогноз.
    /// </summary>
    public DateTime DateTime { get; set; }

    /// <summary>
    /// Источник информации о погоде.
    /// </summary>
    public WeatherSource Source { get; set; }

    /// <summary>
    /// Точка, для которой подготовлен прогноз погоды.
    /// </summary>
    public Point Point { get; set; }

    /// <summary>
    /// Прогноз погоды на дату/время.
    /// </summary>
    public Dictionary<DateTime, WeatherForecastItem> Items { get; set; }
}
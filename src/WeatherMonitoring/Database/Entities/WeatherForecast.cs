using Weather.Domain;

namespace WeatherMonitoring.Database.Entities;

/// <summary>
/// Прогноз погоды.
/// </summary>
public class WeatherForecast
{
    /// <summary>
    /// Идентификатор записи о прогнозе погоды.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Дата и время получения прогноза
    /// </summary>
    public DateTime DateTime { get; set; }

    /// <summary>
    /// Источник информации о прогнозе погоды.
    /// </summary>
    public WeatherSource Source { get; set; }

    /// <summary>
    /// Точка для которой получен прогноз погоды.
    /// </summary>
    public Point? Point { get; set; }

    /// <summary>
    /// Элемент прогноза погоды.
    /// </summary>
    public List<WeatherForecastItem> Items { get; set; }
}
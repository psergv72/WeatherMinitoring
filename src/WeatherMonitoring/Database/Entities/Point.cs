namespace WeatherMonitoring.Database.Entities;

/// <summary>
/// Точка на карте.
/// </summary>
public class Point
{
    /// <summary>
    /// Идентификатор точки.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Наименование населенного пункта.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Широта.
    /// </summary>
    public decimal Latitude { get; set; }

    /// <summary>
    /// Долгота.
    /// </summary>
    public decimal Longitude { get; set; }

    /// <summary>
    /// Высота над уровнем моря.
    /// </summary>
    public float? Altitude { get; set; }

    /// <summary>
    /// Прогнозы погоды.
    /// </summary>
    public List<WeatherForecast> WeatherForecasts { get; set; }
}
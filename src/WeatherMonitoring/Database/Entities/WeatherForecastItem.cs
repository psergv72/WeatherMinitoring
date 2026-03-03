namespace WeatherMonitoring.Database.Entities;

/// <summary>
/// Элемент прогноза погоды.
/// </summary>
public class WeatherForecastItem
{
    public int Id { get; set; }

    /// <summary>
    /// Дата и время прогноза.
    /// </summary>
    public DateTime DateTime { get; set; }

    /// <summary>
    /// Температура воздуха.
    /// </summary>
    public float? Temperature { get; set; }

    /// <summary>
    /// Температура воздуха учитывая восприятие человеком.
    /// </summary>
    public float? FeelsTemperature { get; set; }

    /// <summary>
    /// Относительная влажность воздуха в %.
    /// </summary>
    public float? Humidity { get; set; }

    /// <summary>
    /// Атмосферное давление над уровнем моря.
    /// </summary>
    public float? PressureSeaLevel { get; set; }

    /// <summary>
    /// Атмосферное давление над уровнем земли.
    /// </summary>
    public float? PressureGroundLevel { get; set; }

    /// <summary>
    /// Скорость вертра в м/сек.
    /// </summary>
    public float? WindSpeed { get; set; }

    /// <summary>
    /// Направление ветра в градусах.
    /// </summary>
    public float? WindDirectionDeg { get; set; }

    /// <summary>
    /// Порывы ветра в м/сек.
    /// </summary>
    public float? WindGust { get; set; }

    /// <summary>
    /// Облачность в %.
    /// </summary>
    public float? Clouds { get; set; }
}
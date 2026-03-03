using Weather.Domain;

namespace WeatherMonitoring.Models;

/// <summary>
/// Настройки приложения.
/// </summary>
public class AppSettings
{
    /// <summary>
    /// Источник информации о погоде.
    /// </summary>
    public WeatherSource WeatherSource { get; set; }

    /// <summary>
    /// Список точек для которых мониторится погода.
    /// </summary>
    public Point[] Points { get; set; } = [];
}
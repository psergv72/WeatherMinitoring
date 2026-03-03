namespace WeatherMonitoring.Jobs;

/// <summary>
/// Настройки задачи для работы с погодой.
/// </summary>
public class WeatherJobSettings : JobSettings
{
    /// <summary>
    /// Интервал обработки точек в секундах.
    /// </summary>
    public int PointsIntervalInSeconds { get; set; }
}
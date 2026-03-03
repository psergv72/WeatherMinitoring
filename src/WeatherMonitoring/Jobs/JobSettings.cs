namespace WeatherMonitoring.Jobs;

/// <summary>
/// Настройки задачи
/// </summary>
public class JobSettings
{
    /// <summary>
    /// Включение/выключение задачи.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Интервал выполнения задачи в секундах.
    /// </summary>
    public int IntervalInSeconds { get; set; }
}
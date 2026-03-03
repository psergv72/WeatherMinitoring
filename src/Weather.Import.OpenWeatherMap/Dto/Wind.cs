namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Ветер.
/// </summary>
public class Wind
{
    /// <summary>
    /// Скорость ветра в м/сек.
    /// </summary>
    public float Speed { get; set; }
    
    /// <summary>
    /// Направление ветра в градусах.
    /// </summary>
    public int Deg { get; set; }

    /// <summary>
    /// Порывы ветра в м/сек.
    /// </summary>
    public float Gust { get; set; }
}
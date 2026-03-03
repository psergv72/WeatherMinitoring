namespace Weather.Domain;

/// <summary>
/// Информация о точке.
/// </summary>
public class PointInfo
{
    /// <summary>
    /// Код страны.
    /// </summary>
    public string? Country { get; set; }
    
    /// <summary>
    /// Население.
    /// </summary>
    public int Population {get;set; }

    /// <summary>
    /// Временная зона.
    /// </summary>
    public TimeSpan TimeZone { get; set; }
    
    /// <summary>
    /// Время восхода солнца.
    /// </summary>
    public DateTime SunriseDateTime { get; set; }

    /// <summary>
    /// Время заката солнца.
    /// </summary>
    public DateTime SunsetDateTime {get;set; }
}
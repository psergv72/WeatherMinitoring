namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Координаты.
/// </summary>
public class Coord
{
    /// <summary>
    /// Долгота.
    /// </summary>
    public float Lon { get; set; }
    
    /// <summary>
    /// Широта.
    /// </summary>
    public float Lat { get; set; }
}
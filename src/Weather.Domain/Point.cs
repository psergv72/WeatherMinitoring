namespace Weather.Domain;

/// <summary>
/// Точка на карте.
/// </summary>
public class Point
{
    /// <summary>
    /// Наименование населенного пункта.
    /// </summary>
    public string? Name { get; }

    /// <summary>
    /// Широта.
    /// </summary>
    public float Latitude { get; }

    /// <summary>
    /// Долгота.
    /// </summary>
    public float Longitude { get; }
    
    /// <summary>
    /// Высота над уровнем моря.
    /// </summary>
    public float? Altitude { get; }

    /// <summary>
    /// Информация о точке.
    /// </summary>
    public PointInfo PointInfo { get; set; }

    public Point(string? name, float latitude, float longitude, float? altitude = null)
    {
        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        Altitude = altitude;
    }

    public override string ToString() =>
        $"{(Name == null ? "" : $"Name: {Name}, ")}Latitude: {Latitude}, Longitude: {Longitude}, Altitude: {Altitude}";
}
namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Информация о точке на карте, для которой возвращена погода.
/// </summary>
public class City
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Наименование.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Координаты.
    /// </summary>
    public Coord Coord { get; set; } = new();

    /// <summary>
    /// Код страны.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Население.
    /// </summary>
    public int Population { get; set; }

    /// <summary>
    /// Часовой пояс в формате времени Unix.
    /// </summary>
    public int Timezone { get; set; }

    /// <summary>
    /// Время восхода в формате Unix.
    /// </summary>
    public int Sunrise { get; set; }

    /// <summary>
    /// Время заката в формате Unix.
    /// </summary>
    public int Sunset { get; set; }
}
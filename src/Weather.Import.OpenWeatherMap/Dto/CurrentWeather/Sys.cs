namespace Weather.Import.OpenWeatherMap.Dto.CurrentWeather;

/// <summary>
/// Дополнительные показатели.
/// </summary>
public class Sys
{
    /// <summary>
    /// Тип.
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Код страны.
    /// </summary>
    public string Country { get; set; }

    /// <summary>
    /// Время восхода в формате Unix.
    /// </summary>
    public int Sunrise { get; set; }

    /// <summary>
    /// Время заката в формате Unix. 
    /// </summary>
    public int Sunset { get; set; }
}
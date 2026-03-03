namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Общее описание погоды.
/// </summary>
public class Weather
{
    /// <summary>
    /// Идентификатор типа погоды.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Тип погоды (ясно, ветер, снег и т.д.).
    /// </summary>
    public string? Main { get; set; }

    /// <summary>
    /// Текстовое описание погоды.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Иконка, соответствующая погоде.
    /// </summary>
    public string? Icon { get; set; }

    public WeatherEnum WeatherEnum => ToWeatherMain(Main);

    private WeatherEnum ToWeatherMain(string? value)
    {
        if (Enum.TryParse(value, true, out WeatherEnum weatherMain))
        {
            return weatherMain;
        }

        return WeatherEnum.Unknown;
    }
}
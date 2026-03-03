namespace Weather.Import.OpenWeatherMap.Dto.ForecastWeather;

/// <summary>
/// Прогноз погоды.
/// </summary>
public class OpenWeatherMapWeatherForecast : IWeather
{
    /// <summary>
    /// Количество записей прогноза погоды.
    /// </summary>
    public int Cnt { get; set; }

    /// <summary>
    /// Информация о точке на карте, для которой возвращена погода.
    /// </summary>
    public City City { get; set; }

    /// <summary>
    /// Записи прогноза погоды.
    /// </summary>
    public ListItem[] List { get; set; }

    /// <summary>
    /// Код результата выполнения запроса.
    /// </summary>
    public string Cod { get; set; }

    /// <summary>
    /// Сообщение результата выполнения запроса.
    /// </summary>
    public int Message { get; set; }
}
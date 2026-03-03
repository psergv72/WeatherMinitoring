namespace Weather.Import.OpenWeatherMap.Dto.CurrentWeather;

/// <summary>
/// Текущая погода.
/// </summary>
public class OpenWeatherMapCurrentWeather : IWeather
{
    /// <summary>
    /// Координаты точки.
    /// </summary>
    public Coord? Coord { get; set; }

    /// <summary>
    /// Основные показатели погоды.
    /// </summary>
    public Main? Main { get; set; }
    
    /// <summary>
    /// Ветер.
    /// </summary>
    public Wind? Wind { get; set; }

    /// <summary>
    /// Облачность.
    /// </summary>
    public Clouds? Clouds { get; set; }

    /// <summary>
    /// Тип погоды.
    /// </summary>
    public Weather[]? Weather { get; set; }

    /// <summary>
    /// Дополнительные показатели.
    /// </summary>
    public Sys? Sys { get; set; }

    /// <summary>
    /// Видимость в метрах. Максимальное значение видимости составляет 10 км.
    /// </summary>
    public int Visibility { get; set; }

    /// <summary>
    /// Идентификатор города.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Наименование города.
    /// </summary>
    public string? Name { get; set; }
    
    /// <summary>
    /// Временная зона в формате Unix.
    /// </summary>
    public int Timezone { get; set; }

    //public TimeSpan TimeZoneTimeSpan => TimeSpan.FromSeconds(Timezone);

    /// <summary>
    /// Код результата выполнения запроса.
    /// </summary>
    public int Cod { get; set; }

    /// <summary>
    /// Сообщение результата выполнения запроса.
    /// </summary>
    public string? Message { get; set; }
}
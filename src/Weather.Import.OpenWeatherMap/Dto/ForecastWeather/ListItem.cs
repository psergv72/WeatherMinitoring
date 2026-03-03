namespace Weather.Import.OpenWeatherMap.Dto.ForecastWeather;

/// <summary>
/// Запись прогноза погоды.
/// </summary>
public class ListItem
{
    /// <summary>
    /// Дата и время в формате Unix.
    /// </summary>
    public int Dt { get; set; }

    /// <summary>
    /// Дата и время.
    /// </summary>
    public string? DtTxt { get; set; }

    /// <summary>
    /// Основные показатели погоды.
    /// </summary>
    public Main? Main { get; set; }

    /// <summary>
    /// Типы погоды.
    /// </summary>
    public Weather[]? Weather { get; set; }

    /// <summary>
    /// Облачность.
    /// </summary>
    public Clouds? Clouds { get; set; }

    /// <summary>
    /// Ветер.
    /// </summary>
    public Wind? Wind { get; set; }

    /// <summary>
    /// Снег.
    /// </summary>
    public Snow? Snow { get; set; }

    /// <summary>
    /// Дополнительные показатели.
    /// </summary>
    public Sys? Sys { get; set; }

    /// <summary>
    /// Видимость в метрах. Максимальное значение видимости составляет 10 км.
    /// </summary>
    public int Visibility { get; set; }

    /// <summary>
    /// Вероятность выпадения осадков. Значения параметра варьируются от 0 до 1, где 0 равно 0%, 1 равно 100%.
    /// </summary>
    public float Pop { get; set; }
}
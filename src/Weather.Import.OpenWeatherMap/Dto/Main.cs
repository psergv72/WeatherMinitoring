namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Основные показатели погоды.
/// </summary>
public class Main
{
    /// <summary>
    /// Температура воздуха.
    /// </summary>
    public float Temp { get; set; }

    /// <summary>
    /// Температура воздуха учитывая восприятие человеком.
    /// </summary>
    public float FeelsLike { get; set; }

    /// <summary>
    /// Минимальная температура воздуха.
    /// </summary>
    public float TempMin { get; set; }
    
    /// <summary>
    /// Максимальная температура воздуха.
    /// </summary>
    public float TempMax { get; set; }
    
    /// <summary>
    /// Атмосферное давление.
    /// </summary>
    public int Pressure { get; set; }
    
    /// <summary>
    /// Влажность воздуха.
    /// </summary>
    public int Humidity { get; set; }

    /// <summary>
    /// Атмосферное давление на уровне моря, гПа.
    /// </summary>
    public int SeaLevel { get; set; }

    /// <summary>
    /// Атмосферное давление на уровне земли, гПа.
    /// </summary>
    public int GrndLevel { get; set; }
}
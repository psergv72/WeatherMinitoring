using System.Text.Json.Serialization;

namespace Weather.Import.OpenWeatherMap.Dto;

/// <summary>
/// Снег.
/// </summary>
public class Snow
{
    /// <summary>
    /// За 3 часа.
    /// </summary>
    [JsonPropertyName("3h")]
    public float By3h { get; set; }
}
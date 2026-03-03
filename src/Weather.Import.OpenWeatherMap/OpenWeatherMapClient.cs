using System.Globalization;
using System.Text.Json;
using System.Web;
using Microsoft.Extensions.Options;
using Weather.Domain;
using Weather.Import.OpenWeatherMap.Dto.CurrentWeather;
using Weather.Import.OpenWeatherMap.Dto.ForecastWeather;
using Weather.Import.OpenWeatherMap.Mappings;

namespace Weather.Import.OpenWeatherMap;

public class OpenWeatherMapClient : ICurrentWeatherClient, IForecastWeatherClient
{
    private const string CurrentWeatherBaseUrl = "https://api.openweathermap.org/data/2.5/weather";
    private const string ForecastWeatherBaseUrl = "https://api.openweathermap.org/data/2.5/forecast";

    private readonly HttpClient _client;
    private readonly OpenWeatherMapClientSettings _clientSettings;

    public OpenWeatherMapClient(
        HttpClient client,
        IOptions<OpenWeatherMapClientSettings> settings)
    {
        _client = client;
        _clientSettings = settings.Value;
    }

    public async Task<CurrentWeather?> GetCurrentWeatherAsync(Point point, CancellationToken cancellationToken)
    {
        var weather = await GetWeatherAsync<OpenWeatherMapCurrentWeather>(CurrentWeatherBaseUrl, point, cancellationToken);
        return weather?.ToCurrentWeather();
    }

    public async Task<WeatherForecast?> GetForecastWeatherAsync(Point point, CancellationToken cancellationToken)
    {
        var weather = await GetWeatherAsync<OpenWeatherMapWeatherForecast>(ForecastWeatherBaseUrl, point, cancellationToken);
        return weather?.ToWeatherForecast();
    }

    public async Task<TDto?> GetWeatherAsync<TDto>(string baseUrl, Point point, CancellationToken cancellationToken)
        where TDto : IWeather
    {
        var query = HttpUtility.ParseQueryString(string.Empty);
        if (!string.IsNullOrEmpty(point.Name))
        {
            query.Add("q", point.Name);
        }
        else
        {
            query.Add("lat", point.Latitude.ToString(CultureInfo.InvariantCulture));
            query.Add("lon", point.Longitude.ToString(CultureInfo.InvariantCulture));
        }

        query.Add("units", _clientSettings.Units?.ToString().ToLower());
        query.Add("lang", _clientSettings.Language?.ToString().ToLower());
        query.Add("appid", _clientSettings.AppId);

        var url = string.Join('?', baseUrl, query.ToString());

        using var response = await _client.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return default;
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        var weather = Deserialize<TDto>(content);

        return weather;
    }

    private static T? Deserialize<T>(string content) =>
        JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });
}
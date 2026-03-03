using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using WeatherMonitoring.Extensions;

namespace Weather.Import.MetWeather;

public static class MetWeatherBootstrap
{
    private const string BaseUrl = "https://api.met.no/";

    public static void AddMetWeather(this HostApplicationBuilder builder, string? baseUrl = null)
    {
        builder.Services.ConfigureSettings<MetWeatherClientSettings>(builder.Configuration);

        builder.Services.AddHttpClient<ICurrentWeatherClient, MetWeatherClient>((services, httpClient) =>
        {
            var settings = services.GetRequiredService<IOptions<MetWeatherClientSettings>>().Value;

            httpClient.BaseAddress = new Uri(baseUrl ?? BaseUrl);
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(settings.UserAgent);
        });

        builder.Services.AddHttpClient<IForecastWeatherClient, MetWeatherClient>((services, httpClient) =>
        {
            var settings = services.GetRequiredService<IOptions<MetWeatherClientSettings>>().Value;

            httpClient.BaseAddress = new Uri(baseUrl ?? BaseUrl);
            httpClient.DefaultRequestHeaders.UserAgent.TryParseAdd(settings.UserAgent);
        });
    }
}
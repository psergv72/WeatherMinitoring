using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WeatherMonitoring.Extensions;

namespace Weather.Import.OpenWeatherMap;

public static class OpenWeatherMapBootstrap
{
    public static void AddOpenWeatherMap(this HostApplicationBuilder builder)
    {
        builder.Services.ConfigureSettings<OpenWeatherMapClientSettings>(builder.Configuration);

        builder.Services.AddHttpClient<ICurrentWeatherClient, OpenWeatherMapClient>();
        builder.Services.AddHttpClient<IForecastWeatherClient, OpenWeatherMapClient>();
    }
}
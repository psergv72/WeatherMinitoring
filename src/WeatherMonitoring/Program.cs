using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;
using Weather.Domain;
using Weather.Import.MetWeather;
using Weather.Import.OpenWeatherMap;
using WeatherMonitoring.Database;
using WeatherMonitoring.Extensions;
using WeatherMonitoring.Jobs;
using WeatherMonitoring.Models;

var cancellationTokenSource = new CancellationTokenSource();
var cancellationToken = cancellationTokenSource.Token;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole();

var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
builder.Configuration
    .AddJsonFile("appsettings.json", false, true)
    .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true);

builder.Services.ConfigureSettings<AppSettings>(builder.Configuration);
builder.Services.ConfigureSettings<WeatherDatabaseSettings>(builder.Configuration);

builder.Services.AddScoped<WeatherDatabaseContext>();

var appSettings = builder.Configuration.GetSection(nameof(AppSettings)).Get<AppSettings>();
switch (appSettings?.WeatherSource)
{
    case WeatherSource.OpenWeatherMap:
        builder.AddOpenWeatherMap();
        break;
    case WeatherSource.MetWeather:
        builder.AddMetWeather();
        break;
    default:
        throw new ArgumentOutOfRangeException($"Неизвестный источник погоды: {appSettings?.WeatherSource}");
}

builder.Services.AddQuartz(quartz =>
{
    quartz.AddJob<GetCurrentWeatherJob, GetCurrentWeatherJobSettings>(builder);
    quartz.AddJob<GetForecastWeatherJob, GetForecastWeatherJobSettings>(builder);
});
builder.Services.AddQuartzHostedService(opt =>
{
    opt.WaitForJobsToComplete = true;
});

var host = builder.Build();
await host.RunAsync(cancellationToken);
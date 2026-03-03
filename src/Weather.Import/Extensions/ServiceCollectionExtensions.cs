using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WeatherMonitoring.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureSettings<TSettings>(this IServiceCollection services,
        ConfigurationManager configuration)
        where TSettings : class
    {
        return services
            .Configure<TSettings>(configuration.GetSection(typeof(TSettings).Name));
    }
}
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Quartz;
using WeatherMonitoring.Jobs;

namespace WeatherMonitoring.Extensions;

public static class QuartzExtensions
{
    public static IServiceCollectionQuartzConfigurator AddJob<TJob, TSettings>(this IServiceCollectionQuartzConfigurator quartz, HostApplicationBuilder builder)
        where TJob : IJob
        where TSettings : JobSettings
    {
        builder.Services.ConfigureSettings<TSettings>(builder.Configuration);

        var settings = builder.Configuration.GetSection(typeof(TSettings).Name).Get<TSettings>();
        if (!(settings?.Enabled ?? false))
        {
            return quartz;
        }

        var jobKey = new JobKey($"{typeof(TJob).Name}");

        quartz.AddJob<TJob>(opts => opts.WithIdentity(jobKey));

        quartz.AddTrigger(opts => opts
            .ForJob(jobKey)
            .WithIdentity($"{jobKey.Name}-trigger")
            .StartNow()
            .WithSimpleSchedule(schedule => schedule
                .WithIntervalInSeconds(settings.IntervalInSeconds)
                .RepeatForever()));

        return quartz;
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WeatherMonitoring.Database.Entities;

namespace WeatherMonitoring.Database;

public class WeatherDatabaseContext : DbContext
{
    private readonly WeatherDatabaseSettings _settings;

    public DbSet<WeatherForecast> WeatherForecasts { get; set; }
    public DbSet<WeatherForecastItem> WeatherForecastItems { get; set; }
    public DbSet<Point> Points { get; set; }

    public WeatherDatabaseContext(IOptions<WeatherDatabaseSettings> settings)
    {
        _settings = settings.Value;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_settings.ConnectionString);
    }
}
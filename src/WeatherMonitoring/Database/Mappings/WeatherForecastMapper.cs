using Riok.Mapperly.Abstractions;
using Weather.Domain;

namespace WeatherMonitoring.Database.Mappings;

[Mapper]
public static partial class WeatherForecastMapper
{
    [MapperIgnoreTarget(nameof(Entities.WeatherForecast.Id))]
    public static partial Entities.WeatherForecast ToEntity(this WeatherForecast model);

    [MapperIgnoreTarget(nameof(Entities.WeatherForecastItem.Id))]
    [MapProperty(nameof(keyValuePair.Key), nameof(Entities.WeatherForecast.DateTime))]
    [MapNestedProperties(nameof(keyValuePair.Value))]
    public static partial Entities.WeatherForecastItem KeyValuePairToWeatherForecastItem(KeyValuePair<DateTime, WeatherForecastItem> keyValuePair);

    [MapperIgnoreTarget(nameof(Entities.Point.Id))]
    [MapperIgnoreTarget(nameof(Entities.Point.WeatherForecasts))]
    [MapperIgnoreSource(nameof(Point.PointInfo))]
    public static partial Entities.Point PointModelToPointEntity(Point model);

    [MapperIgnoreSource(nameof(Entities.WeatherForecast.Id))]
    public static partial WeatherForecast ToModel(this Entities.WeatherForecast entity);

    [MapperIgnoreTarget(nameof(Entities.WeatherForecastItem.Id))]
    public static KeyValuePair<DateTime, WeatherForecastItem> WeatherForecastItemToKeyValuePair(
        Entities.WeatherForecastItem item)
    {
        return new KeyValuePair<DateTime, WeatherForecastItem>(item.DateTime, EntityWeatherForecastItemToModelWeatherForecastItem(item));
    }

    [MapperIgnoreSource(nameof(entity.Id))]
    [MapperIgnoreSource(nameof(entity.DateTime))]
    public static partial WeatherForecastItem EntityWeatherForecastItemToModelWeatherForecastItem(Entities.WeatherForecastItem entity);

    [MapperIgnoreSource(nameof(Entities.Point.Id))]
    [MapperIgnoreSource(nameof(Entities.Point.WeatherForecasts))]
    [MapperIgnoreTarget(nameof(Point.PointInfo))]
    public static partial Point PointEntityToPointModel(Entities.Point entity);
}
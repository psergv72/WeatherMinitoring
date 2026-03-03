# WeatherMinitoring

Демонстрационное приложение для мониторинга погоды. Информация о погоде запрашивается с публичных сервисов.

## Настройки

Для работы приложения необходимо внести изменения в настроечных файлах **appsettings.json** или **appsettings.(EnvironmentName).json**.

### Настройки приложения:

```
  "AppSettings": {
    "WeatherSource": "<SOURCE>"
  },
```

 - **WeatherSource** - источник данных погоды. Допустимы значения: OpenWeatherMap или MetWeather.
   - **OpenWeatherMap** - сервис данных погоды https://openweathermap.org
   - **MetWeather** - сервис данных погоды https://api.met.no

### Настройки сервисов погоды:

#### Настройки сервиса OpenWeatherMap:

```
  "OpenWeatherMapClientSettings": {
    "AppId": "<API key>",
    "Units": "Metric",
    "Language": "RU"
  },
```

 - **AppId** - ключ идентификации приложения для запросов погоды. Выдается на странице [API keys](https://home.openweathermap.org/api_keys) в личном кабинете пользователя.
 - **Units** - выбор единиц измерения запрашиваемых данных. Допустимы значения: Standard, Metric, Imperial.
 - **Language** - язык, на котором должны возвращаться результаты.

#### Настройки сервиса MET Weather:

```
  "MetWeatherClientSettings": {
    "UserAgent": "<USER AGENT>"
  }
```

 - **UserAgent** - наименование пользовательского агента приложения, запрашивающего данные с сервиса погоды MET Weather. Правила выбора корректного значения описаны на странице [Terms of Service](https://api.met.no/doc/TermsOfService).

### Настройки задач запросов с сервисов погоды:

#### Задача запросов текущей погоды:

```
  "GetCurrentWeatherJobSettings": {
    "Enabled": false,
    "IntervalInSeconds": 60
  }
```

 - **Enabled** - включение/выключение задачи
 - **IntervalInSeconds** - интервал запросов к сервису погоды в секундах

#### Задача запросов прогнозов погоды:

```
  "GetForecastWeatherJobSettings": {
    "Enabled": true,
    "IntervalInSeconds": 60
  }
```

 - **Enabled** - включение/выключение задачи
 - **IntervalInSeconds** - интервал запросов к сервису погоды в секундах

## Лицензии

В приложении используются сервисы погоды:

- [OpenWeatherMap API](https://openweathermap.org/api)
- [MET Weather API](https://api.met.no/weatherapi/)
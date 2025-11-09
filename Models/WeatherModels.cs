using System;
using System.Text.Json.Serialization;

namespace openUTILS.Models;

public sealed record WeatherResult(
    double Latitude,
    double Longitude,
    string Timezone,
    string ObservedAt,
    double TemperatureC,
    double WindSpeedKph,
    double WindDirectionDegrees,
    int WeatherCode,
    bool IsDaytime);

public sealed record WeatherCodeDescription(int Code, string Description);

public sealed record WeatherCodeWithIcon(
    int Code,
    WeatherCodeDetails Day,
    WeatherCodeDetails Night);

public sealed record WeatherCodeDetails(
    string Description,
    string Image);

public sealed record OpenMeteoForecastResponse(
    double Latitude,
    double Longitude,
    [property: JsonPropertyName("generationtime_ms")] double GenerationTimeMs,
    [property: JsonPropertyName("utc_offset_seconds")] int UtcOffsetSeconds,
    string Timezone,
    [property: JsonPropertyName("timezone_abbreviation")] string TimezoneAbbreviation,
    double Elevation,
    [property: JsonPropertyName("current_weather_units")] OpenMeteoCurrentWeatherUnits CurrentWeatherUnits,
    [property: JsonPropertyName("current_weather")] OpenMeteoCurrentWeather? CurrentWeather);

public sealed record OpenMeteoCurrentWeather(
    string Time,
    [property: JsonPropertyName("interval")] int Interval,
    [property: JsonPropertyName("temperature")] double Temperature,
    [property: JsonPropertyName("windspeed")] double WindSpeed,
    [property: JsonPropertyName("winddirection")] double WindDirection,
    [property: JsonPropertyName("weathercode")] int WeatherCode,
    [property: JsonPropertyName("is_day")] int IsDay);

public sealed record OpenMeteoCurrentWeatherUnits(
    string Time,
    [property: JsonPropertyName("interval")] string Interval,
    string Temperature,
    string Windspeed,
    string Winddirection,
    [property: JsonPropertyName("weathercode")] string WeatherCode);

public static class WeatherCodeCatalog
{
    public static IReadOnlyList<WeatherCodeDescription> All { get; } =
    [
        new(0, "Clear sky"),
        new(1, "Mainly clear"),
        new(2, "Partly cloudy"),
        new(3, "Overcast"),
        new(45, "Fog"),
        new(48, "Depositing rime fog"),
        new(51, "Light drizzle"),
        new(53, "Moderate drizzle"),
        new(55, "Dense intensity drizzle"),
        new(56, "Light freezing drizzle"),
        new(57, "Dense intensity freezing drizzle"),
        new(61, "Slight rain"),
        new(63, "Moderate rain"),
        new(65, "Heavy intensity rain"),
        new(66, "Light freezing rain"),
        new(67, "Heavy intensity freezing rain"),
        new(71, "Slight snow fall"),
        new(73, "Moderate snow fall"),
        new(75, "Heavy intensity snow fall"),
        new(77, "Snow grains"),
        new(80, "Slight rain showers"),
        new(81, "Moderate rain showers"),
        new(82, "Violent rain showers"),
        new(85, "Slight snow showers"),
        new(86, "Heavy snow showers"),
        new(95, "Slight or moderate thunderstorm"),
        new(96, "Thunderstorm with slight hail"),
        new(99, "Thunderstorm with heavy hail")
    ];

    public static string GetDescription(int code)
    {
        var item = All.FirstOrDefault(x => x.Code == code);
        return item?.Description ?? $"Unknown weather code: {code}";
    }

    public static string? GetImageUrl(int code, bool isDay)
    {
        var item = AllWithIcons.FirstOrDefault(x => x.Code == code);
        if (item is null) return null;
        return isDay ? item.Day.Image : item.Night.Image;
    }

    public static IReadOnlyList<WeatherCodeWithIcon> AllWithIcons { get; } =
    [
        new(0, new("Sunny", "http://openweathermap.org/img/wn/01d@2x.png"), new("Clear", "http://openweathermap.org/img/wn/01n@2x.png")),
        new(1, new("Mainly Sunny", "http://openweathermap.org/img/wn/01d@2x.png"), new("Mainly Clear", "http://openweathermap.org/img/wn/01n@2x.png")),
        new(2, new("Partly Cloudy", "http://openweathermap.org/img/wn/02d@2x.png"), new("Partly Cloudy", "http://openweathermap.org/img/wn/02n@2x.png")),
        new(3, new("Cloudy", "http://openweathermap.org/img/wn/03d@2x.png"), new("Cloudy", "http://openweathermap.org/img/wn/03n@2x.png")),
        new(45, new("Foggy", "http://openweathermap.org/img/wn/50d@2x.png"), new("Foggy", "http://openweathermap.org/img/wn/50n@2x.png")),
        new(48, new("Rime Fog", "http://openweathermap.org/img/wn/50d@2x.png"), new("Rime Fog", "http://openweathermap.org/img/wn/50n@2x.png")),
        new(51, new("Light Drizzle", "http://openweathermap.org/img/wn/09d@2x.png"), new("Light Drizzle", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(53, new("Drizzle", "http://openweathermap.org/img/wn/09d@2x.png"), new("Drizzle", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(55, new("Heavy Drizzle", "http://openweathermap.org/img/wn/09d@2x.png"), new("Heavy Drizzle", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(56, new("Light Freezing Drizzle", "http://openweathermap.org/img/wn/09d@2x.png"), new("Light Freezing Drizzle", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(57, new("Freezing Drizzle", "http://openweathermap.org/img/wn/09d@2x.png"), new("Freezing Drizzle", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(61, new("Light Rain", "http://openweathermap.org/img/wn/10d@2x.png"), new("Light Rain", "http://openweathermap.org/img/wn/10n@2x.png")),
        new(63, new("Rain", "http://openweathermap.org/img/wn/10d@2x.png"), new("Rain", "http://openweathermap.org/img/wn/10n@2x.png")),
        new(65, new("Heavy Rain", "http://openweathermap.org/img/wn/10d@2x.png"), new("Heavy Rain", "http://openweathermap.org/img/wn/10n@2x.png")),
        new(66, new("Light Freezing Rain", "http://openweathermap.org/img/wn/10d@2x.png"), new("Light Freezing Rain", "http://openweathermap.org/img/wn/10n@2x.png")),
        new(67, new("Freezing Rain", "http://openweathermap.org/img/wn/10d@2x.png"), new("Freezing Rain", "http://openweathermap.org/img/wn/10n@2x.png")),
        new(71, new("Light Snow", "http://openweathermap.org/img/wn/13d@2x.png"), new("Light Snow", "http://openweathermap.org/img/wn/13n@2x.png")),
        new(73, new("Snow", "http://openweathermap.org/img/wn/13d@2x.png"), new("Snow", "http://openweathermap.org/img/wn/13n@2x.png")),
        new(75, new("Heavy Snow", "http://openweathermap.org/img/wn/13d@2x.png"), new("Heavy Snow", "http://openweathermap.org/img/wn/13n@2x.png")),
        new(77, new("Snow Grains", "http://openweathermap.org/img/wn/13d@2x.png"), new("Snow Grains", "http://openweathermap.org/img/wn/13n@2x.png")),
        new(80, new("Light Showers", "http://openweathermap.org/img/wn/09d@2x.png"), new("Light Showers", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(81, new("Showers", "http://openweathermap.org/img/wn/09d@2x.png"), new("Showers", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(82, new("Heavy Showers", "http://openweathermap.org/img/wn/09d@2x.png"), new("Heavy Showers", "http://openweathermap.org/img/wn/09n@2x.png")),
        new(85, new("Light Snow Showers", "http://openweathermap.org/img/wn/13d@2x.png"), new("Light Snow Showers", "http://openweathermap.org/img/wn/13n@2x.png")),
        new(86, new("Snow Showers", "http://openweathermap.org/img/wn/13d@2x.png"), new("Snow Showers", "http://openweathermap.org/img/wn/13n@2x.png")),
        new(95, new("Thunderstorm", "http://openweathermap.org/img/wn/11d@2x.png"), new("Thunderstorm", "http://openweathermap.org/img/wn/11n@2x.png")),
        new(96, new("Light Thunderstorms With Hail", "http://openweathermap.org/img/wn/11d@2x.png"), new("Light Thunderstorms With Hail", "http://openweathermap.org/img/wn/11n@2x.png")),
        new(99, new("Thunderstorm With Hail", "http://openweathermap.org/img/wn/11d@2x.png"), new("Thunderstorm With Hail", "http://openweathermap.org/img/wn/11n@2x.png"))
    ];
}

public sealed record Measurement<T>(T Value, string Unit);

public sealed record WeatherObservationResponse(
    WeatherLocation Location,
    WeatherTimezone Timezone,
    WeatherMetadata Metadata,
    WeatherMeasurements Weather)
{
    public static WeatherObservationResponse From(OpenMeteoForecastResponse forecast)
    {
        if (forecast.CurrentWeather is null)
        {
            throw new ArgumentException("Forecast does not include current weather data.", nameof(forecast));
        }

        var current = forecast.CurrentWeather;
        var units = forecast.CurrentWeatherUnits;

        return new WeatherObservationResponse(
            Location: new WeatherLocation(
                Latitude: new Measurement<double>(forecast.Latitude, "°"),
                Longitude: new Measurement<double>(forecast.Longitude, "°"),
                Elevation: new Measurement<double>(forecast.Elevation, "m")),
            Timezone: new WeatherTimezone(
                Name: forecast.Timezone,
                Abbreviation: forecast.TimezoneAbbreviation,
                UtcOffset: new Measurement<int>(forecast.UtcOffsetSeconds, "seconds")),
            Metadata: new WeatherMetadata(
                GenerationTime: new Measurement<double>(forecast.GenerationTimeMs, "ms")),
            Weather: new WeatherMeasurements(
                Time: new Measurement<string>(current.Time, "iso8601"),
                Interval: new Measurement<int>(current.Interval, "seconds"),
                Temperature: new Measurement<double>(current.Temperature, units.Temperature),
                Windspeed: new Measurement<double>(current.WindSpeed, units.Windspeed),
                WindDirection: new Measurement<double>(current.WindDirection, units.Winddirection),
                WeatherCode: new Measurement<int>(current.WeatherCode, units.WeatherCode),
                IsDay: new Measurement<bool>(current.IsDay == 1, "boolean")));
    }
}

public sealed record WindObservationResponse(
    WeatherLocation Location,
    WeatherTimezone Timezone,
    WeatherMetadata Metadata,
    WindMeasurements Wind)
{
    public static WindObservationResponse From(OpenMeteoForecastResponse forecast)
    {
        if (forecast.CurrentWeather is null)
        {
            throw new ArgumentException("Forecast does not include current weather data.", nameof(forecast));
        }

        var current = forecast.CurrentWeather;
        var units = forecast.CurrentWeatherUnits;

        return new WindObservationResponse(
            Location: new WeatherLocation(
                Latitude: new Measurement<double>(forecast.Latitude, "°"),
                Longitude: new Measurement<double>(forecast.Longitude, "°"),
                Elevation: new Measurement<double>(forecast.Elevation, "m")),
            Timezone: new WeatherTimezone(
                Name: forecast.Timezone,
                Abbreviation: forecast.TimezoneAbbreviation,
                UtcOffset: new Measurement<int>(forecast.UtcOffsetSeconds, "seconds")),
            Metadata: new WeatherMetadata(
                GenerationTime: new Measurement<double>(forecast.GenerationTimeMs, "ms")),
            Wind: new WindMeasurements(
                Time: new Measurement<string>(current.Time, "iso8601"),
                Interval: new Measurement<int>(current.Interval, "seconds"),
                Speed: new Measurement<double>(current.WindSpeed, units.Windspeed),
                Direction: new Measurement<double>(current.WindDirection, units.Winddirection)));
    }
}

public sealed record WeatherLocation(
    Measurement<double> Latitude,
    Measurement<double> Longitude,
    Measurement<double> Elevation);

public sealed record WeatherTimezone(
    string Name,
    string Abbreviation,
    [property: JsonPropertyName("utc_offset")] Measurement<int> UtcOffset);

public sealed record WeatherMetadata(
    [property: JsonPropertyName("generation_time")] Measurement<double> GenerationTime);

public sealed record WeatherMeasurements(
    Measurement<string> Time,
    Measurement<int> Interval,
    Measurement<double> Temperature,
    Measurement<double> Windspeed,
    [property: JsonPropertyName("winddirection")] Measurement<double> WindDirection,
    [property: JsonPropertyName("weathercode")] Measurement<int> WeatherCode,
    [property: JsonPropertyName("is_day")] Measurement<bool> IsDay);

public sealed record WindMeasurements(
    Measurement<string> Time,
    Measurement<int> Interval,
    Measurement<double> Speed,
    Measurement<double> Direction);


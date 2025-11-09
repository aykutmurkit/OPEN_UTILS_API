using System.Net;
using System.Net.Http.Json;
using openUTILS.Models;

namespace openUTILS.Services;

public interface IOpenMeteoService
{
    Task<OpenMeteoForecastResponse> GetForecastAsync(double latitude, double longitude, CancellationToken cancellationToken);
    Task<WeatherResult> GetCurrentWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken);
}

public sealed class OpenMeteoService(IHttpClientFactory httpClientFactory) : IOpenMeteoService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

    public async Task<OpenMeteoForecastResponse> GetForecastAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("open-meteo");

        var requestPath = FormattableString.Invariant(
            $"v1/forecast?latitude={latitude}&longitude={longitude}&current_weather=true&timezone=auto");

        using var response = await client.GetAsync(requestPath, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new OpenMeteoServiceException(
                message: "Failed to fetch data from Open-Meteo",
                statusCode: response.StatusCode,
                detail: string.IsNullOrWhiteSpace(error)
                    ? "Open-Meteo did not return a response body."
                    : error);
        }

        var forecast =
            await response.Content.ReadFromJsonAsync<OpenMeteoForecastResponse>(cancellationToken: cancellationToken);

        if (forecast is null)
        {
            throw new OpenMeteoServiceException(
                message: "Incomplete weather data",
                statusCode: HttpStatusCode.BadGateway,
                detail: "Open-Meteo response was empty.");
        }

        if (forecast.CurrentWeather is null)
        {
            throw new OpenMeteoServiceException(
                message: "Incomplete weather data",
                statusCode: HttpStatusCode.BadGateway,
                detail: "Open-Meteo response did not include current weather data.");
        }

        return forecast;
    }

    public async Task<WeatherResult> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken)
    {
        var forecast = await GetForecastAsync(latitude, longitude, cancellationToken);
        var current = forecast.CurrentWeather!;

        return new WeatherResult(
            Latitude: forecast.Latitude,
            Longitude: forecast.Longitude,
            Timezone: forecast.Timezone,
            ObservedAt: current.Time,
            TemperatureC: current.Temperature,
            WindSpeedKph: current.WindSpeed,
            WindDirectionDegrees: current.WindDirection,
            WeatherCode: current.WeatherCode,
            IsDaytime: current.IsDay == 1);
    }
}

public sealed class OpenMeteoServiceException(string message, HttpStatusCode statusCode, string detail) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public string Detail { get; } = detail;
}


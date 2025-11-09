using Microsoft.AspNetCore.Mvc;
using openUTILS.Models;
using openUTILS.Services;

namespace openUTILS.Endpoints;

public static class WeatherEndpoints
{
    public static IEndpointRouteBuilder MapWeatherEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/weather", async (
                [FromQuery] double latitude,
                [FromQuery] double longitude,
                IOpenMeteoService openMeteoService,
                CancellationToken cancellationToken) =>
                await HandleWeatherRequest(
                    latitude,
                    longitude,
                    openMeteoService,
                    cancellationToken,
                    forecast => Results.Ok(WeatherObservationResponse.From(forecast))))
            .WithName("GetWeather")
            .WithTags("Weather")
            .Produces<WeatherObservationResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Get current weather observation for coordinates.";
                operation.Description = "Returns a structured view of the latest Open-Meteo observation, including location, timezone, metadata, and weather details.";

                var latitudeParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("latitude", StringComparison.OrdinalIgnoreCase));
                if (latitudeParam is not null)
                {
                    latitudeParam.Description = "Latitude in decimal degrees (range -90 to 90).";
                }

                var longitudeParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("longitude", StringComparison.OrdinalIgnoreCase));
                if (longitudeParam is not null)
                {
                    longitudeParam.Description = "Longitude in decimal degrees (range -180 to 180).";
                }

                operation.Responses["200"].Description = "Current weather observation returned successfully.";
                operation.Responses["400"].Description = "Invalid coordinate input.";
                operation.Responses["502"].Description = "Open-Meteo did not provide weather data.";

                return operation;
            });

        endpoints.MapGet("/weather/wind", async (
                [FromQuery] double latitude,
                [FromQuery] double longitude,
                IOpenMeteoService openMeteoService,
                CancellationToken cancellationToken) =>
                await HandleWeatherRequest(
                    latitude,
                    longitude,
                    openMeteoService,
                    cancellationToken,
                    forecast => Results.Ok(WindObservationResponse.From(forecast))))
            .WithName("GetWind")
            .WithTags("Weather")
            .Produces<WindObservationResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Get current wind data for coordinates.";
                operation.Description = "Fetches current wind speed and direction from Open-Meteo using latitude and longitude.";

                var latitudeParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("latitude", StringComparison.OrdinalIgnoreCase));
                if (latitudeParam is not null)
                {
                    latitudeParam.Description = "Latitude in decimal degrees (range -90 to 90).";
                }

                var longitudeParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("longitude", StringComparison.OrdinalIgnoreCase));
                if (longitudeParam is not null)
                {
                    longitudeParam.Description = "Longitude in decimal degrees (range -180 to 180).";
                }

                operation.Responses["200"].Description = "Current wind data returned successfully.";
                operation.Responses["400"].Description = "Invalid coordinate input.";
                operation.Responses["502"].Description = "Open-Meteo did not provide wind data.";

                return operation;
            });

        endpoints.MapGet("/weather/weatherCode", () => Results.Ok(WeatherCodeCatalog.All))
            .WithName("GetWeatherCode")
            .WithTags("Weather")
            .Produces<IEnumerable<WeatherCodeDescription>>(StatusCodes.Status200OK)
            .WithOpenApi(operation =>
            {
                operation.Summary = "List weather code meanings.";
                operation.Description = "Returns the list of Open-Meteo weather codes with their human readable descriptions.";

                operation.Parameters.Clear();

                operation.Responses["200"].Description = "Weather code descriptions returned successfully.";

                return operation;
            });

        endpoints.MapGet("/weather/weatherCodeWithIcon", () => Results.Ok(WeatherCodeCatalog.AllWithIcons))
            .WithName("GetWeatherCodeWithIcon")
            .WithTags("Weather")
            .Produces<IEnumerable<WeatherCodeWithIcon>>(StatusCodes.Status200OK)
            .WithOpenApi(operation =>
            {
                operation.Summary = "List weather codes with icons.";
                operation.Description = "Returns weather codes with descriptions and icon URLs for both day and night conditions.";

                operation.Parameters.Clear();

                operation.Responses["200"].Description = "Weather code descriptions with icons returned successfully.";

                return operation;
            });

        endpoints.MapGet("/weather/icon", async (
                [FromQuery] int code,
                [FromQuery] string timeOfDay,
                IHttpClientFactory httpClientFactory,
                CancellationToken cancellationToken) =>
            {
                // Validate timeOfDay parameter
                var isDay = timeOfDay?.ToLowerInvariant() switch
                {
                    "day" => true,
                    "night" => false,
                    _ => (bool?)null
                };

                if (!isDay.HasValue)
                {
                    return Results.BadRequest("Invalid timeOfDay parameter. Valid values: 'day' or 'night'.");
                }

                // Get the image URL for the given code and time of day
                var imageUrl = WeatherCodeCatalog.GetImageUrl(code, isDay.Value);
                if (imageUrl is null)
                {
                    return Results.NotFound($"Weather code {code} not found.");
                }

                try
                {
                    // Fetch the image from the URL
                    var httpClient = httpClientFactory.CreateClient();
                    var imageBytes = await httpClient.GetByteArrayAsync(imageUrl, cancellationToken);

                    // Return the image as PNG
                    return Results.File(imageBytes, "image/png");
                }
                catch (HttpRequestException ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: StatusCodes.Status503ServiceUnavailable,
                        title: "Failed to fetch weather icon");
                }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return Results.Problem(
                        detail: "Weather icon request timed out.",
                        statusCode: StatusCodes.Status504GatewayTimeout,
                        title: "Icon fetch timeout");
                }
            })
            .WithName("GetWeatherIcon")
            .WithTags("Weather")
            .Produces(StatusCodes.Status200OK, contentType: "image/png")
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Get weather icon image.";
                operation.Description = @"Returns the weather icon image for a given WMO weather code and time of day.

**Parameters:**
- `code`: WMO weather code (e.g., 0, 1, 2, 3, 45, 51, 61, 71, 80, 95, etc.)
- `timeOfDay`: Either 'day' or 'night'

**Example:** `/weather/icon?code=61&timeOfDay=day`";

                var codeParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("code", StringComparison.OrdinalIgnoreCase));
                if (codeParam is not null)
                {
                    codeParam.Description = "WMO weather code (0-99).";
                }

                var timeParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("timeOfDay", StringComparison.OrdinalIgnoreCase));
                if (timeParam is not null)
                {
                    timeParam.Description = "Time of day: 'day' or 'night'.";
                }

                operation.Responses["200"].Description = "Weather icon image returned successfully.";
                operation.Responses["400"].Description = "Invalid timeOfDay parameter.";
                operation.Responses["404"].Description = "Weather code not found.";
                operation.Responses["503"].Description = "Failed to fetch weather icon from external source.";
                operation.Responses["504"].Description = "Weather icon request timed out.";

                return operation;
            });

        return endpoints;
    }

    private static async Task<IResult> HandleWeatherRequest(
        double latitude,
        double longitude,
        IOpenMeteoService openMeteoService,
        CancellationToken cancellationToken,
        Func<OpenMeteoForecastResponse, IResult> onSuccess)
    {
        if (latitude is < -90 or > 90)
        {
            return Results.BadRequest("Latitude must be between -90 and 90 degrees.");
        }

        if (longitude is < -180 or > 180)
        {
            return Results.BadRequest("Longitude must be between -180 and 180 degrees.");
        }

        try
        {
            var forecast = await openMeteoService.GetForecastAsync(latitude, longitude, cancellationToken);
            return onSuccess(forecast);
        }
        catch (OpenMeteoServiceException ex)
        {
            return Results.Problem(
                detail: ex.Detail,
                statusCode: (int)ex.StatusCode,
                title: ex.Message);
        }
        catch (HttpRequestException ex)
        {
            return Results.Problem(
                detail: ex.Message,
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Failed to reach Open-Meteo");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Problem(
                detail: "Open-Meteo request timed out.",
                statusCode: StatusCodes.Status504GatewayTimeout,
                title: "Open-Meteo timeout");
        }
    }
}


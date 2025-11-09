using Microsoft.AspNetCore.Mvc;
using openUTILS.Models;
using openUTILS.Services;

namespace openUTILS.Endpoints;

public static class OsrmEndpoints
{
    public static IEndpointRouteBuilder MapOsrmEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/route", async (
                [FromBody] CoordinateRequest request,
                IOsrmService osrmService,
                CancellationToken cancellationToken) =>
            {
                if (request?.Coordinates is null || request.Coordinates.Count < 2)
                {
                    return Results.BadRequest("At least 2 coordinate pairs are required.");
                }

                var profile = NormalizeProfile(request.Profile);
                if (profile is null)
                {
                    return Results.BadRequest("Invalid profile. Valid values: 'driving', 'walking', 'cycling'.");
                }

                var coordinates = request.Coordinates
                    .Select(c => (c.Latitude, c.Longitude))
                    .ToList();

                foreach (var (lat, lon) in coordinates)
                {
                    if (lat is < -90 or > 90)
                    {
                        return Results.BadRequest($"Invalid latitude: {lat}. Must be between -90 and 90.");
                    }
                    if (lon is < -180 or > 180)
                    {
                        return Results.BadRequest($"Invalid longitude: {lon}. Must be between -180 and 180.");
                    }
                }

                try
                {
                    var result = await osrmService.GetRouteAsync(coordinates, profile, cancellationToken);
                    return Results.Ok(result);
                }
                catch (OsrmServiceException ex)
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
                        title: "Failed to reach OSRM");
                }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return Results.Problem(
                        detail: "OSRM request timed out.",
                        statusCode: StatusCodes.Status504GatewayTimeout,
                        title: "OSRM timeout");
                }
            })
            .WithName("GetRoute")
            .WithTags("Routing")
            .Produces<RouteResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Calculate route between coordinates.";
                operation.Description = @"Uses OSRM to calculate the optimal route between multiple coordinates. 

**Supported Profiles:**
- `driving` (default): Car routing
- `walking`: Pedestrian routing  
- `cycling`: Bicycle routing

Send coordinates and optional profile as JSON.";

                operation.Responses["200"].Description = "Route calculated successfully.";
                operation.Responses["400"].Description = "Invalid coordinates, profile, or insufficient coordinate pairs.";
                operation.Responses["502"].Description = "OSRM did not provide valid data.";
                operation.Responses["503"].Description = "Could not reach OSRM service.";
                operation.Responses["504"].Description = "OSRM request timed out.";

                return operation;
            });

        endpoints.MapPost("/route/table", async (
                [FromBody] CoordinateRequest request,
                IOsrmService osrmService,
                CancellationToken cancellationToken) =>
            {
                if (request?.Coordinates is null || request.Coordinates.Count < 2)
                {
                    return Results.BadRequest("At least 2 coordinate pairs are required.");
                }

                var profile = NormalizeProfile(request.Profile);
                if (profile is null)
                {
                    return Results.BadRequest("Invalid profile. Valid values: 'driving', 'walking', 'cycling'.");
                }

                var coordinates = request.Coordinates
                    .Select(c => (c.Latitude, c.Longitude))
                    .ToList();

                foreach (var (lat, lon) in coordinates)
                {
                    if (lat is < -90 or > 90)
                    {
                        return Results.BadRequest($"Invalid latitude: {lat}. Must be between -90 and 90.");
                    }
                    if (lon is < -180 or > 180)
                    {
                        return Results.BadRequest($"Invalid longitude: {lon}. Must be between -180 and 180.");
                    }
                }

                try
                {
                    var result = await osrmService.GetTableAsync(coordinates, profile, cancellationToken);
                    return Results.Ok(result);
                }
                catch (OsrmServiceException ex)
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
                        title: "Failed to reach OSRM");
                }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return Results.Problem(
                        detail: "OSRM request timed out.",
                        statusCode: StatusCodes.Status504GatewayTimeout,
                        title: "OSRM timeout");
                }
            })
            .WithName("GetRouteTable")
            .WithTags("Routing")
            .Produces<TableResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Calculate distance/duration matrix.";
                operation.Description = @"Uses OSRM to calculate distances and durations between all coordinate pairs. 

**Supported Profiles:**
- `driving` (default): Car routing
- `walking`: Pedestrian routing  
- `cycling`: Bicycle routing

Send coordinates and optional profile as JSON.";

                operation.Responses["200"].Description = "Distance/duration matrix calculated successfully.";
                operation.Responses["400"].Description = "Invalid coordinates, profile, or insufficient coordinate pairs.";
                operation.Responses["502"].Description = "OSRM did not provide valid data.";
                operation.Responses["503"].Description = "Could not reach OSRM service.";
                operation.Responses["504"].Description = "OSRM request timed out.";

                return operation;
            });

        endpoints.MapPost("/route/match", async (
                [FromBody] CoordinateRequest request,
                IOsrmService osrmService,
                CancellationToken cancellationToken) =>
            {
                if (request?.Coordinates is null || request.Coordinates.Count < 2)
                {
                    return Results.BadRequest("At least 2 coordinate pairs are required.");
                }

                var profile = NormalizeProfile(request.Profile);
                if (profile is null)
                {
                    return Results.BadRequest("Invalid profile. Valid values: 'driving', 'walking', 'cycling'.");
                }

                var coordinates = request.Coordinates
                    .Select(c => (c.Latitude, c.Longitude))
                    .ToList();

                foreach (var (lat, lon) in coordinates)
                {
                    if (lat is < -90 or > 90)
                    {
                        return Results.BadRequest($"Invalid latitude: {lat}. Must be between -90 and 90.");
                    }
                    if (lon is < -180 or > 180)
                    {
                        return Results.BadRequest($"Invalid longitude: {lon}. Must be between -180 and 180.");
                    }
                }

                try
                {
                    var result = await osrmService.MatchAsync(coordinates, profile, cancellationToken);
                    return Results.Ok(result);
                }
                catch (OsrmServiceException ex)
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
                        title: "Failed to reach OSRM");
                }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return Results.Problem(
                        detail: "OSRM request timed out.",
                        statusCode: StatusCodes.Status504GatewayTimeout,
                        title: "OSRM timeout");
                }
            })
            .WithName("MatchRoute")
            .WithTags("Routing")
            .Produces<MatchResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Match GPS trace to road network.";
                operation.Description = @"Uses OSRM to match a GPS trace (sequence of coordinates) to the road network. 

**Supported Profiles:**
- `driving` (default): Car routing
- `walking`: Pedestrian routing  
- `cycling`: Bicycle routing

Send coordinates and optional profile as JSON.";

                operation.Responses["200"].Description = "Route matched successfully.";
                operation.Responses["400"].Description = "Invalid coordinates, profile, or insufficient coordinate pairs.";
                operation.Responses["502"].Description = "OSRM did not provide valid data.";
                operation.Responses["503"].Description = "Could not reach OSRM service.";
                operation.Responses["504"].Description = "OSRM request timed out.";

                return operation;
            });

        return endpoints;
    }

    private static string? NormalizeProfile(string? profile)
    {
        if (string.IsNullOrWhiteSpace(profile))
            return "driving"; // default

        return profile.ToLowerInvariant() switch
        {
            "driving" or "car" or "auto" => "driving",
            "walking" or "walk" or "foot" => "walking",
            "cycling" or "cycle" or "bike" or "bicycle" => "cycling",
            _ => null
        };
    }
}

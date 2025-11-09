using Microsoft.AspNetCore.Mvc;
using openUTILS.Models;
using openUTILS.Services;

namespace openUTILS.Endpoints;

public static class NominatimEndpoints
{
    public static IEndpointRouteBuilder MapNominatimEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/location/search", async (
                [FromQuery] string q,
                [FromQuery] int limit,
                INominatimService nominatimService,
                CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(q))
                {
                    return Results.BadRequest("Query parameter 'q' is required.");
                }

                if (limit <= 0 || limit > 50)
                {
                    return Results.BadRequest("Limit must be between 1 and 50.");
                }

                try
                {
                    var results = await nominatimService.SearchAsync(q, limit, cancellationToken);
                    return Results.Ok(results);
                }
                catch (NominatimServiceException ex)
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
                        title: "Failed to reach Nominatim");
                }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return Results.Problem(
                        detail: "Nominatim request timed out.",
                        statusCode: StatusCodes.Status504GatewayTimeout,
                        title: "Nominatim timeout");
                }
            })
            .WithName("SearchLocation")
            .WithTags("Location")
            .Produces<List<LocationSearchResult>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Search for locations by name.";
                operation.Description = "Uses OpenStreetMap Nominatim API to search for locations by query string.";

                var queryParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("q", StringComparison.OrdinalIgnoreCase));
                if (queryParam is not null)
                {
                    queryParam.Description = "Location query string (e.g., 'Istanbul, Turkey').";
                }

                var limitParam = operation.Parameters.FirstOrDefault(p =>
                    p.Name.Equals("limit", StringComparison.OrdinalIgnoreCase));
                if (limitParam is not null)
                {
                    limitParam.Description = "Maximum number of results to return (1-50).";
                }

                operation.Responses["200"].Description = "Location search results returned successfully.";
                operation.Responses["400"].Description = "Invalid query or limit parameter.";
                operation.Responses["502"].Description = "Nominatim did not provide valid data.";
                operation.Responses["503"].Description = "Could not reach Nominatim service.";
                operation.Responses["504"].Description = "Nominatim request timed out.";

                return operation;
            });

        endpoints.MapGet("/location/reverse", async (
                [FromQuery] double latitude,
                [FromQuery] double longitude,
                INominatimService nominatimService,
                CancellationToken cancellationToken) =>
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
                    var result = await nominatimService.ReverseGeocodeAsync(latitude, longitude, cancellationToken);
                    return Results.Ok(result);
                }
                catch (NominatimServiceException ex)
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
                        title: "Failed to reach Nominatim");
                }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return Results.Problem(
                        detail: "Nominatim request timed out.",
                        statusCode: StatusCodes.Status504GatewayTimeout,
                        title: "Nominatim timeout");
                }
            })
            .WithName("ReverseGeocode")
            .WithTags("Location")
            .Produces<ReverseGeocodeResult>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout)
            .WithOpenApi(operation =>
            {
                operation.Summary = "Reverse geocode coordinates to location.";
                operation.Description = "Uses OpenStreetMap Nominatim API to convert latitude/longitude to a readable address.";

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

                operation.Responses["200"].Description = "Reverse geocode result returned successfully.";
                operation.Responses["400"].Description = "Invalid coordinate input.";
                operation.Responses["502"].Description = "Nominatim did not provide valid data.";
                operation.Responses["503"].Description = "Could not reach Nominatim service.";
                operation.Responses["504"].Description = "Nominatim request timed out.";

                return operation;
            });

        return endpoints;
    }
}


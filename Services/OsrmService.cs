using System.Net;
using System.Net.Http.Json;
using openUTILS.Models;

namespace openUTILS.Services;

public interface IOsrmService
{
    Task<RouteResponse> GetRouteAsync(List<(double latitude, double longitude)> coordinates, string profile, CancellationToken cancellationToken);
    Task<TableResponse> GetTableAsync(List<(double latitude, double longitude)> coordinates, string profile, CancellationToken cancellationToken);
    Task<MatchResponse> MatchAsync(List<(double latitude, double longitude)> coordinates, string profile, CancellationToken cancellationToken);
}

public sealed class OsrmService(IHttpClientFactory httpClientFactory) : IOsrmService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

    public async Task<RouteResponse> GetRouteAsync(
        List<(double latitude, double longitude)> coordinates,
        string profile,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("osrm");

        var coordinatesString = string.Join(";", coordinates.Select(c =>
            FormattableString.Invariant($"{c.longitude},{c.latitude}")));

        var requestPath = $"route/v1/{profile}/{coordinatesString}?overview=full&geometries=geojson&steps=true";

        using var response = await client.GetAsync(requestPath, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new OsrmServiceException(
                message: "Failed to fetch route from OSRM",
                statusCode: response.StatusCode,
                detail: string.IsNullOrWhiteSpace(error)
                    ? "OSRM did not return a response body."
                    : error);
        }

        var result = await response.Content.ReadFromJsonAsync<RouteResponse>(cancellationToken: cancellationToken);

        if (result is null || result.Code != "Ok")
        {
            throw new OsrmServiceException(
                message: "Invalid response from OSRM",
                statusCode: HttpStatusCode.BadGateway,
                detail: result?.Code ?? "OSRM response could not be parsed.");
        }

        return result;
    }

    public async Task<TableResponse> GetTableAsync(
        List<(double latitude, double longitude)> coordinates,
        string profile,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("osrm");

        var coordinatesString = string.Join(";", coordinates.Select(c =>
            FormattableString.Invariant($"{c.longitude},{c.latitude}")));

        var requestPath = $"table/v1/{profile}/{coordinatesString}";

        using var response = await client.GetAsync(requestPath, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new OsrmServiceException(
                message: "Failed to fetch table from OSRM",
                statusCode: response.StatusCode,
                detail: string.IsNullOrWhiteSpace(error)
                    ? "OSRM did not return a response body."
                    : error);
        }

        var result = await response.Content.ReadFromJsonAsync<TableResponse>(cancellationToken: cancellationToken);

        if (result is null || result.Code != "Ok")
        {
            throw new OsrmServiceException(
                message: "Invalid response from OSRM",
                statusCode: HttpStatusCode.BadGateway,
                detail: result?.Code ?? "OSRM response could not be parsed.");
        }

        return result;
    }

    public async Task<MatchResponse> MatchAsync(
        List<(double latitude, double longitude)> coordinates,
        string profile,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("osrm");

        var coordinatesString = string.Join(";", coordinates.Select(c =>
            FormattableString.Invariant($"{c.longitude},{c.latitude}")));

        var requestPath = $"match/v1/{profile}/{coordinatesString}?overview=full&geometries=geojson";

        using var response = await client.GetAsync(requestPath, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new OsrmServiceException(
                message: "Failed to match route from OSRM",
                statusCode: response.StatusCode,
                detail: string.IsNullOrWhiteSpace(error)
                    ? "OSRM did not return a response body."
                    : error);
        }

        var result = await response.Content.ReadFromJsonAsync<MatchResponse>(cancellationToken: cancellationToken);

        if (result is null || result.Code != "Ok")
        {
            throw new OsrmServiceException(
                message: "Invalid response from OSRM",
                statusCode: HttpStatusCode.BadGateway,
                detail: result?.Code ?? "OSRM response could not be parsed.");
        }

        return result;
    }
}

public sealed class OsrmServiceException(string message, HttpStatusCode statusCode, string detail) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public string Detail { get; } = detail;
}


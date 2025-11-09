using System.Net;
using System.Net.Http.Json;
using openUTILS.Models;

namespace openUTILS.Services;

public interface INominatimService
{
    Task<List<LocationSearchResult>> SearchAsync(string query, int limit, CancellationToken cancellationToken);
    Task<ReverseGeocodeResult> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken);
}

public sealed class NominatimService(IHttpClientFactory httpClientFactory) : INominatimService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

    public async Task<List<LocationSearchResult>> SearchAsync(
        string query,
        int limit,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("nominatim");

        var requestPath = $"search?q={Uri.EscapeDataString(query)}&format=json&limit={limit}";

        using var response = await client.GetAsync(requestPath, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new NominatimServiceException(
                message: "Failed to fetch data from Nominatim",
                statusCode: response.StatusCode,
                detail: string.IsNullOrWhiteSpace(error)
                    ? "Nominatim did not return a response body."
                    : error);
        }

        var results =
            await response.Content.ReadFromJsonAsync<List<LocationSearchResult>>(cancellationToken: cancellationToken);

        if (results is null)
        {
            throw new NominatimServiceException(
                message: "Invalid response from Nominatim",
                statusCode: HttpStatusCode.BadGateway,
                detail: "Nominatim response could not be parsed.");
        }

        return results;
    }

    public async Task<ReverseGeocodeResult> ReverseGeocodeAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("nominatim");

        var requestPath = FormattableString.Invariant(
            $"reverse?lat={latitude}&lon={longitude}&format=json");

        using var response = await client.GetAsync(requestPath, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new NominatimServiceException(
                message: "Failed to fetch data from Nominatim",
                statusCode: response.StatusCode,
                detail: string.IsNullOrWhiteSpace(error)
                    ? "Nominatim did not return a response body."
                    : error);
        }

        var result =
            await response.Content.ReadFromJsonAsync<ReverseGeocodeResult>(cancellationToken: cancellationToken);

        if (result is null)
        {
            throw new NominatimServiceException(
                message: "Invalid response from Nominatim",
                statusCode: HttpStatusCode.BadGateway,
                detail: "Nominatim response could not be parsed.");
        }

        return result;
    }
}

public sealed class NominatimServiceException(string message, HttpStatusCode statusCode, string detail) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public string Detail { get; } = detail;
}


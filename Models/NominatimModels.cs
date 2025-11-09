using System.Text.Json.Serialization;

namespace openUTILS.Models;

public sealed record LocationSearchResult(
    [property: JsonPropertyName("place_id")] long PlaceId,
    [property: JsonPropertyName("licence")] string Licence,
    [property: JsonPropertyName("osm_type")] string OsmType,
    [property: JsonPropertyName("osm_id")] long OsmId,
    [property: JsonPropertyName("lat")] string Latitude,
    [property: JsonPropertyName("lon")] string Longitude,
    [property: JsonPropertyName("class")] string Class,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("place_rank")] int PlaceRank,
    [property: JsonPropertyName("importance")] double Importance,
    [property: JsonPropertyName("addresstype")] string AddressType,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("display_name")] string DisplayName,
    [property: JsonPropertyName("boundingbox")] List<string> BoundingBox);

public sealed record ReverseGeocodeResult(
    [property: JsonPropertyName("place_id")] long PlaceId,
    [property: JsonPropertyName("licence")] string Licence,
    [property: JsonPropertyName("osm_type")] string OsmType,
    [property: JsonPropertyName("osm_id")] long OsmId,
    [property: JsonPropertyName("lat")] string Latitude,
    [property: JsonPropertyName("lon")] string Longitude,
    [property: JsonPropertyName("class")] string Class,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("place_rank")] int PlaceRank,
    [property: JsonPropertyName("importance")] double Importance,
    [property: JsonPropertyName("addresstype")] string AddressType,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("display_name")] string DisplayName,
    [property: JsonPropertyName("address")] Address? Address,
    [property: JsonPropertyName("boundingbox")] List<string> BoundingBox);

public sealed record Address(
    [property: JsonPropertyName("road")] string? Road,
    [property: JsonPropertyName("suburb")] string? Suburb,
    [property: JsonPropertyName("city")] string? City,
    [property: JsonPropertyName("county")] string? County,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("postcode")] string? Postcode,
    [property: JsonPropertyName("country")] string? Country,
    [property: JsonPropertyName("country_code")] string? CountryCode);


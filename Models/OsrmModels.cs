using System.Text.Json.Serialization;

namespace openUTILS.Models;

public sealed record CoordinateRequest(
    [property: JsonPropertyName("coordinates")] List<CoordinatePair> Coordinates,
    [property: JsonPropertyName("profile")] string? Profile);

public sealed record CoordinatePair(
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude);

public enum RouteProfile
{
    Driving,
    Walking,
    Cycling
}

public sealed record RouteResponse(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("routes")] List<Route> Routes,
    [property: JsonPropertyName("waypoints")] List<Waypoint> Waypoints);

public sealed record Route(
    [property: JsonPropertyName("geometry")] Geometry Geometry,
    [property: JsonPropertyName("legs")] List<RouteLeg> Legs,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("duration")] double Duration,
    [property: JsonPropertyName("weight_name")] string WeightName,
    [property: JsonPropertyName("weight")] double Weight);

public sealed record RouteLeg(
    [property: JsonPropertyName("steps")] List<RouteStep> Steps,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("duration")] double Duration,
    [property: JsonPropertyName("summary")] string Summary,
    [property: JsonPropertyName("weight")] double Weight);

public sealed record RouteStep(
    [property: JsonPropertyName("geometry")] Geometry Geometry,
    [property: JsonPropertyName("maneuver")] Maneuver Maneuver,
    [property: JsonPropertyName("mode")] string Mode,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("duration")] double Duration,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("weight")] double Weight);

public sealed record Geometry(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("coordinates")] List<List<double>> Coordinates);

public sealed record Maneuver(
    [property: JsonPropertyName("location")] List<double> Location,
    [property: JsonPropertyName("bearing_before")] int BearingBefore,
    [property: JsonPropertyName("bearing_after")] int BearingAfter,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("modifier")] string? Modifier);

public sealed record Waypoint(
    [property: JsonPropertyName("hint")] string Hint,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] List<double> Location);

public sealed record TableResponse(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("durations")] List<List<double?>> Durations,
    [property: JsonPropertyName("distances")] List<List<double?>> Distances,
    [property: JsonPropertyName("sources")] List<TableWaypoint> Sources,
    [property: JsonPropertyName("destinations")] List<TableWaypoint> Destinations);

public sealed record TableWaypoint(
    [property: JsonPropertyName("hint")] string Hint,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] List<double> Location);

public sealed record MatchResponse(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("matchings")] List<Matching> Matchings,
    [property: JsonPropertyName("tracepoints")] List<Tracepoint?> Tracepoints);

public sealed record Matching(
    [property: JsonPropertyName("confidence")] double Confidence,
    [property: JsonPropertyName("geometry")] Geometry Geometry,
    [property: JsonPropertyName("legs")] List<RouteLeg> Legs,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("duration")] double Duration,
    [property: JsonPropertyName("weight_name")] string WeightName,
    [property: JsonPropertyName("weight")] double Weight);

public sealed record Tracepoint(
    [property: JsonPropertyName("hint")] string Hint,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] List<double> Location,
    [property: JsonPropertyName("matchings_index")] int MatchingsIndex,
    [property: JsonPropertyName("waypoint_index")] int WaypointIndex,
    [property: JsonPropertyName("alternatives_count")] int AlternativesCount);


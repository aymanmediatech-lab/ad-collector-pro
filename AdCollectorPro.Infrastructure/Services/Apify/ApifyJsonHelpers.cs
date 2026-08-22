using System.Globalization;
using System.Text.Json;

namespace AdCollectorPro.Infrastructure.Services.Apify;

/// <summary>
/// Defensive JSON field extraction for Apify dataset items.
///
/// IMPORTANT: Apify doesn't define one fixed schema for "Facebook ads" --
/// every actor author picks their own field names, and some nest fields
/// under a "snapshot" object mirroring Meta's internal ad-card structure.
/// Without a live actor run to inspect, this provider can't know the exact
/// shape your chosen actor produces, so every lookup here tries several
/// plausible spellings/locations (flat and "snapshot.*") rather than
/// committing to one. <b>Verify against your actor's actual output in the
/// Apify Console and extend the candidate lists below if a field comes back
/// empty that you know the actor provides.</b>
/// </summary>
internal static class ApifyJsonHelpers
{
    /// <summary>Tries each candidate path (dot-separated for nesting, e.g. "snapshot.body.text") in order; returns the first non-empty string found.</summary>
    public static string? GetFirstString(JsonElement item, params string[] candidatePaths)
    {
        foreach (var path in candidatePaths)
        {
            if (TryResolvePath(item, path, out var value) && value.ValueKind == JsonValueKind.String)
            {
                var text = value.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                    return text;
            }
        }

        return null;
    }

    /// <summary>Same as <see cref="GetFirstString"/> but for the first non-empty array of strings (e.g. a list of image/video URLs).</summary>
    public static IReadOnlyList<string> GetFirstStringArray(JsonElement item, params string[] candidatePaths)
    {
        foreach (var path in candidatePaths)
        {
            if (TryResolvePath(item, path, out var value) && value.ValueKind == JsonValueKind.Array)
            {
                var items = value.EnumerateArray()
                    .Select(e => e.ValueKind == JsonValueKind.String ? e.GetString() : null)
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s!)
                    .ToList();

                if (items.Count > 0)
                    return items;
            }
        }

        return [];
    }

    /// <summary>
    /// For arrays of objects (e.g. a "videos" array of `{ video_hd_url, ... }`),
    /// tries each candidate (arrayPath, propertyName) pair and returns the
    /// first non-empty string found in any matching element.
    /// </summary>
    public static string? GetFirstFromObjectArray(JsonElement item, string arrayPath, params string[] propertyNames)
    {
        if (!TryResolvePath(item, arrayPath, out var array) || array.ValueKind != JsonValueKind.Array)
            return null;

        foreach (var element in array.EnumerateArray())
        {
            foreach (var propertyName in propertyNames)
            {
                if (element.ValueKind == JsonValueKind.Object &&
                    element.TryGetProperty(propertyName, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                {
                    var text = value.GetString();
                    if (!string.IsNullOrWhiteSpace(text))
                        return text;
                }
            }
        }

        return null;
    }

    public static bool? GetFirstBool(JsonElement item, params string[] candidatePaths)
    {
        foreach (var path in candidatePaths)
        {
            if (TryResolvePath(item, path, out var value) &&
                value.ValueKind is JsonValueKind.True or JsonValueKind.False)
            {
                return value.GetBoolean();
            }
        }

        return null;
    }

    /// <summary>
    /// Tries each candidate path for a date, accepting either a JSON number
    /// (Unix seconds -- confirmed how curious_coder/facebook-ads-library-
    /// scraper reports start_date/end_date, NOT as a string) or a string
    /// (Unix seconds as text, or an ISO/formatted date).
    /// </summary>
    public static DateOnly? GetFirstDate(JsonElement item, params string[] candidatePaths)
    {
        foreach (var path in candidatePaths)
        {
            if (!TryResolvePath(item, path, out var value))
                continue;

            if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var unixSeconds) && unixSeconds > 0)
                return DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(unixSeconds).UtcDateTime);

            if (value.ValueKind != JsonValueKind.String)
                continue;

            var text = value.GetString();
            if (string.IsNullOrWhiteSpace(text))
                continue;

            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var unixFromString) && unixFromString > 0)
                return DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(unixFromString).UtcDateTime);

            if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
                return DateOnly.FromDateTime(parsed.UtcDateTime);
        }

        return null;
    }

    public static int? GetFirstInt(JsonElement item, params string[] candidatePaths)
    {
        foreach (var path in candidatePaths)
        {
            if (TryResolvePath(item, path, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number))
                return number;
        }

        return null;
    }

    private static bool TryResolvePath(JsonElement root, string dottedPath, out JsonElement value)
    {
        var current = root;
        foreach (var segment in dottedPath.Split('.'))
        {
            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out current))
            {
                value = default;
                return false;
            }
        }

        value = current;
        return true;
    }
}

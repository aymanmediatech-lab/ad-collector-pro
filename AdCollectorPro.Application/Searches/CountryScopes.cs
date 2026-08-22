namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Resolves the frontend's single Country Selector value into a concrete
/// list of ISO-3166 country codes to scope a search to. Kept centralized so
/// "what does GCC mean" is defined in exactly one place (project §17).
/// </summary>
public static class CountryScopes
{
    public const string Global = "GLOBAL";

    private static readonly Dictionary<string, string[]> NamedGroups = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GCC"] = ["SA", "AE", "KW", "QA", "BH", "OM"],
    };

    /// <summary>Default when the caller doesn't specify a scope at all.</summary>
    public static readonly IReadOnlyList<string> DefaultCountries = ["EG", "SA", "AE"];

    public static readonly IReadOnlyList<string> AllKnownSelectorValues =
        ["EG", "SA", "AE", "KW", "QA", "BH", "OM", "GCC", Global];

    /// <summary>
    /// Turns a raw selector value (a single country code, "GCC", "GLOBAL",
    /// or null/empty) into a concrete country-code list. "GLOBAL" resolves
    /// to an empty list, which providers interpret as "no country filter".
    /// </summary>
    public static IReadOnlyList<string> Resolve(string? selectorValue)
    {
        if (string.IsNullOrWhiteSpace(selectorValue))
            return DefaultCountries;

        var trimmed = selectorValue.Trim();

        if (string.Equals(trimmed, Global, StringComparison.OrdinalIgnoreCase))
            return [];

        if (NamedGroups.TryGetValue(trimmed, out var group))
            return group;

        return [trimmed.ToUpperInvariant()];
    }

    public static bool IsKnownSelectorValue(string? value) =>
        AllKnownSelectorValues.Contains(value, StringComparer.OrdinalIgnoreCase);
}

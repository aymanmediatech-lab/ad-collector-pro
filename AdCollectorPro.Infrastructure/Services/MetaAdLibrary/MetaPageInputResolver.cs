using System.Text.RegularExpressions;

namespace AdCollectorPro.Infrastructure.Services.MetaAdLibrary;

internal enum MetaInputKind
{
    /// <summary>Numeric Meta Page ID, or a vanity username -- callable directly as a Graph API node.</summary>
    PageId,
    Username,

    /// <summary>Free text (a page name with spaces, or an Instagram-only handle) -- falls back to Ad Library search.</summary>
    SearchTerm
}

internal readonly record struct MetaInputIdentifier(MetaInputKind Kind, string Value);

/// <summary>
/// Reduces a raw user search input (page name, handle, Facebook/Instagram
/// URL, or numeric Page ID -- project §3 item 1) down to something callable
/// against the Graph API: either a direct node identifier (Page ID or
/// single-token vanity username), or a free-text search term to fall back
/// to when a direct lookup isn't possible.
/// </summary>
internal static partial class MetaPageInputResolver
{
    [GeneratedRegex(@"facebook\.com/profile\.php\?id=(?<id>\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex FacebookProfileIdRegex();

    [GeneratedRegex(@"facebook\.com/(?:pages/[^/]+/)?(?<name>[A-Za-z0-9\.\-_]+)/?(?:\?.*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex FacebookUrlRegex();

    [GeneratedRegex(@"instagram\.com/(?<handle>[A-Za-z0-9\.\-_]+)/?(?:\?.*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex InstagramUrlRegex();

    public static MetaInputIdentifier Resolve(string rawInput)
    {
        var trimmed = rawInput.Trim();

        var profileMatch = FacebookProfileIdRegex().Match(trimmed);
        if (profileMatch.Success)
            return new MetaInputIdentifier(MetaInputKind.PageId, profileMatch.Groups["id"].Value);

        var urlMatch = FacebookUrlRegex().Match(trimmed);
        if (urlMatch.Success)
        {
            var name = urlMatch.Groups["name"].Value;
            return name.All(char.IsDigit)
                ? new MetaInputIdentifier(MetaInputKind.PageId, name)
                : new MetaInputIdentifier(MetaInputKind.Username, name);
        }

        // Instagram-only handles aren't directly resolvable to a Facebook
        // Page ID via the Graph API -- fall back to search, using just the
        // handle (not the full URL) as the search term.
        var instagramMatch = InstagramUrlRegex().Match(trimmed);
        if (instagramMatch.Success)
            return new MetaInputIdentifier(MetaInputKind.SearchTerm, instagramMatch.Groups["handle"].Value);

        if (trimmed.StartsWith('@'))
            return new MetaInputIdentifier(MetaInputKind.SearchTerm, trimmed.TrimStart('@'));

        // Multi-word input (e.g. "TechGear Hub") can't be a vanity
        // username or Page ID -- always a text search.
        if (trimmed.Any(char.IsWhiteSpace))
            return new MetaInputIdentifier(MetaInputKind.SearchTerm, trimmed);

        if (trimmed.Length >= 6 && trimmed.All(char.IsDigit))
            return new MetaInputIdentifier(MetaInputKind.PageId, trimmed);

        return new MetaInputIdentifier(MetaInputKind.Username, trimmed);
    }
}

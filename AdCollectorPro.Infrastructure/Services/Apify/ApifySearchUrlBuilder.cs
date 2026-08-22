using System.Text.RegularExpressions;
using AdCollectorPro.Infrastructure.Services.MetaAdLibrary;

namespace AdCollectorPro.Infrastructure.Services.Apify;

/// <summary>
/// Builds the single Ad Library/Facebook URL passed to the actor's "urls"
/// input field (project item 3 -- resolve as precisely as possible rather
/// than always falling back to a fuzzy keyword search). Reuses
/// MetaPageInputResolver's classification (same assembly, internal) so the
/// "page name, handle, URL, or Page ID" rules stay defined in one place.
/// </summary>
internal static partial class ApifySearchUrlBuilder
{
    [GeneratedRegex(@"view_all_page_id=(?<id>\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex ViewAllPageIdRegex();

    public static string Build(string rawInput, string primaryCountry)
    {
        var trimmed = rawInput.Trim();

        // Most reliable case: the user pasted a Meta Ad Library URL that's
        // already scoped to one advertiser's page (view_all_page_id=...).
        // Rebuild it cleanly with our own country/status params rather than
        // trusting whatever the pasted URL happened to contain.
        var viewAllPageIdMatch = ViewAllPageIdRegex().Match(trimmed);
        if (viewAllPageIdMatch.Success)
        {
            var pageId = viewAllPageIdMatch.Groups["id"].Value;
            return $"https://www.facebook.com/ads/library/?active_status=all&ad_type=all" +
                   $"&country={Uri.EscapeDataString(primaryCountry)}&view_all_page_id={pageId}";
        }

        var identifier = MetaPageInputResolver.Resolve(trimmed);

        return identifier.Kind switch
        {
            // A Page ID or vanity username -- this actor accepts a bare
            // facebook.com/{page} URL directly and scrapes that page's ads
            // itself (see "How to scrape ads run by facebook pages" in the
            // actor's docs), which is more precise than a keyword search.
            MetaInputKind.PageId or MetaInputKind.Username =>
                $"https://www.facebook.com/{Uri.EscapeDataString(identifier.Value)}",

            // Free text (a page name with spaces, or an Instagram handle) --
            // fall back to a keyword search across the Ad Library.
            _ => $"https://www.facebook.com/ads/library/?active_status=all&ad_type=all" +
                 $"&country={Uri.EscapeDataString(primaryCountry)}&q={Uri.EscapeDataString(identifier.Value)}" +
                 "&search_type=keyword_unordered&media_type=all",
        };
    }
}

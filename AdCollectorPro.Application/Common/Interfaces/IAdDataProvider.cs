using AdCollectorPro.Application.Common.Models;

namespace AdCollectorPro.Application.Common.Interfaces;

/// <summary>
/// Abstraction over "however we currently get ad data" (project §8). The
/// rest of the Application layer depends only on this interface, never on
/// a concrete provider — so the collection workflow, scoring, and API stay
/// unchanged whether ads come from a licensed third-party data vendor, the
/// official Meta Ad Library API, or (in development/tests) canned mock data.
///
/// Implementations own their own retry/timeout/rate-limiting policy and
/// must respect the CancellationToken; they must not implement techniques
/// intended to bypass authentication, access controls, or CAPTCHAs.
/// </summary>
public interface IAdDataProvider
{
    /// <summary>
    /// Short, stable name for logging/diagnostics (e.g. "Mock", "MetaAdLibrary").
    /// </summary>
    string ProviderName { get; }

    /// <summary>
    /// Resolves a raw search input (page name, handle, Facebook/Instagram
    /// URL, or Page ID) to a concrete Meta page. Returns null when nothing
    /// matches — callers should surface this as "advertiser not found"
    /// rather than throwing.
    /// </summary>
    /// <param name="countryCodes">
    /// ISO-3166 country codes the search is scoped to (project §3 "Filter
    /// ads based on... Country"). Never empty -- callers resolve a default
    /// before invoking a provider. A provider that isn't country-aware
    /// (e.g. Mock) may simply ignore it.
    /// </param>
    Task<CollectedAdvertiser?> ResolveAdvertiserAsync(string rawInput, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default);

    /// <summary>
    /// Collects the currently observable ads for a resolved Meta page.
    /// Returns an empty list (never null) when the page has no ads.
    /// </summary>
    Task<IReadOnlyList<CollectedAd>> GetAdsAsync(string metaPageId, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default);
}

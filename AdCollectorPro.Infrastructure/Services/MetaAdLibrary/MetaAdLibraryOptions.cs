namespace AdCollectorPro.Infrastructure.Services.MetaAdLibrary;

/// <summary>
/// Configuration for the official Meta Ad Library Graph API integration
/// (https://www.facebook.com/ads/library/api) -- Meta's documented, public
/// interface for this data, as opposed to the site's internal/undocumented
/// endpoints (project §8: prefer official APIs over reverse-engineered
/// ones; never bypass access controls). Bound from the "MetaAdLibrary"
/// appsettings section via IOptions&lt;MetaAdLibraryOptions&gt;.
/// </summary>
public sealed class MetaAdLibraryOptions
{
    public const string SectionName = "MetaAdLibrary";

    /// <summary>
    /// Meta Graph API access token (from a registered Meta developer app).
    /// Required whenever this provider is active. Must come from
    /// configuration/environment/user-secrets -- never hardcoded or
    /// committed (project §15).
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    public string GraphApiBaseUrl { get; set; } = "https://graph.facebook.com";

    /// <summary>
    /// Graph API version segment (e.g. "v21.0"). Configurable so it can be
    /// bumped as Meta deprecates older versions, without a code change.
    /// </summary>
    public string GraphApiVersion { get; set; } = "v21.0";

    /// <summary>
    /// ISO-3166 country codes passed as ad_reached_countries -- required by
    /// the API on every ads_archive call. At least one is required.
    /// </summary>
    public string[] AdReachedCountries { get; set; } = ["US"];

    /// <summary>Ads requested per Graph API page (ads_archive paging).</summary>
    public int PageSize { get; set; } = 100;

    /// <summary>
    /// Hard cap on total ads collected per GetAdsAsync call, across all
    /// pages, to bound latency/cost against very large advertisers.
    /// </summary>
    public int MaxAdsPerCollection { get; set; } = 500;

    /// <summary>
    /// Best-effort enrichment: fetch each ad's public ad_snapshot_url page
    /// (a link the API itself returns) and parse it for fields the JSON API
    /// doesn't expose (direct media URL, landing page). This depends on
    /// Meta's unversioned HTML and can silently degrade to nulls if the
    /// markup changes -- disable here if it becomes unreliable.
    /// </summary>
    public bool EnableSnapshotEnrichment { get; set; } = true;

    public int SnapshotEnrichmentTimeoutSeconds { get; set; } = 10;

    public int RequestTimeoutSeconds { get; set; } = 30;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(AccessToken))
            throw new InvalidOperationException(
                $"{nameof(AccessToken)} is required when the MetaAdLibrary provider is enabled. " +
                "Set it via configuration/environment/user-secrets -- never in source control.");

        if (AdReachedCountries is null || AdReachedCountries.Length == 0)
            throw new InvalidOperationException($"{nameof(AdReachedCountries)} must contain at least one country code.");

        if (PageSize is < 1 or > 250)
            throw new InvalidOperationException($"{nameof(PageSize)} must be between 1 and 250.");

        if (MaxAdsPerCollection < 1)
            throw new InvalidOperationException($"{nameof(MaxAdsPerCollection)} must be positive.");

        if (SnapshotEnrichmentTimeoutSeconds < 1)
            throw new InvalidOperationException($"{nameof(SnapshotEnrichmentTimeoutSeconds)} must be positive.");

        if (RequestTimeoutSeconds < 1)
            throw new InvalidOperationException($"{nameof(RequestTimeoutSeconds)} must be positive.");
    }
}

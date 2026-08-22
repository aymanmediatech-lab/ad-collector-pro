namespace AdCollectorPro.Infrastructure.Services.Apify;

/// <summary>
/// Configuration for the Apify-backed ad data provider -- a licensed
/// third-party data vendor's own documented REST API (not a scraper we
/// operate ourselves against Meta directly; project §8's "official APIs or
/// permitted public interfaces" principle is satisfied at the Apify layer,
/// same as buying data from any other commercial vendor). Bound from the
/// "Apify" appsettings section.
/// </summary>
public sealed class ApifyOptions
{
    public const string SectionName = "Apify";

    /// <summary>Apify API token (Settings -> Integrations in the Apify Console). Required. Never hardcoded (project §15).</summary>
    public string ApiToken { get; set; } = string.Empty;

    /// <summary>
    /// The specific actor to run, e.g. "username~actor-name" or the actor's
    /// numeric/short id from the Apify Console. There is no single canonical
    /// "Facebook Ads Library" actor -- different authors publish different
    /// ones with different input/output shapes, so this must be configured
    /// to whichever one you've chosen and verified.
    /// </summary>
    public string ActorId { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = "https://api.apify.com/v2";

    /// <summary>Requested item cap passed to the actor (field name varies by actor -- see ApifyAdDataProvider).</summary>
    public int MaxAdsPerCollection { get; set; } = 200;

    /// <summary>
    /// Passed as the actor's "scrapeAdDetails" input -- enables richer
    /// per-ad fields (EU transparency, reach, etc). Defaults on since the
    /// product needs ad copy/media, not just headline counts.
    /// </summary>
    public bool ScrapeAdDetails { get; set; } = true;

    /// <summary>Passed as "scrapePageAds.activeStatus" -- "all" | "active" | "inactive".</summary>
    public string ActiveStatus { get; set; } = "all";

    /// <summary>Passed as "scrapePageAds.sortBy".</summary>
    public string SortBy { get; set; } = "impressions_desc";

    /// <summary>
    /// Seconds Apify is allowed to keep the actor running before the
    /// run-sync-get-dataset-items call gives up and returns whatever
    /// finished so far (Apify's own "timeout" query parameter).
    /// </summary>
    public int RunTimeoutSeconds { get; set; } = 120;

    /// <summary>HttpClient timeout -- must exceed RunTimeoutSeconds by a safety margin, since the actor run blocks the HTTP call.</summary>
    public int RequestTimeoutSeconds { get; set; } = 150;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ApiToken))
            throw new InvalidOperationException(
                $"{nameof(ApiToken)} is required when the Apify provider is enabled. " +
                "Set it via configuration/environment/user-secrets -- never in source control.");

        if (string.IsNullOrWhiteSpace(ActorId))
            throw new InvalidOperationException(
                $"{nameof(ActorId)} is required -- set it to the specific Apify actor you've chosen (there is no single default).");

        if (MaxAdsPerCollection < 1)
            throw new InvalidOperationException($"{nameof(MaxAdsPerCollection)} must be positive.");

        if (RunTimeoutSeconds < 1)
            throw new InvalidOperationException($"{nameof(RunTimeoutSeconds)} must be positive.");

        if (RequestTimeoutSeconds <= RunTimeoutSeconds)
            throw new InvalidOperationException($"{nameof(RequestTimeoutSeconds)} must be greater than {nameof(RunTimeoutSeconds)} so the HTTP call doesn't time out before Apify does.");
    }
}

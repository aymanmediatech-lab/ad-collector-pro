using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Domain.Entities;

/// <summary>
/// A single normalized ad creative collected from Meta Ad Library.
/// All properties here must be either directly observable from the source
/// data or a simple, explainable derivation of it (see project §5 —
/// observable data vs. inferred intelligence).
/// </summary>
public class Ad
{
    public Guid Id { get; private set; }

    public Guid AdvertiserId { get; private set; }
    public Advertiser Advertiser { get; private set; } = default!;

    public Guid? SearchJobId { get; private set; }
    public SearchJob? SearchJob { get; private set; }

    /// <summary>
    /// Meta's own ad archive identifier (the id shown in Ad Library URLs).
    /// Used for de-duplication across repeated collections.
    /// </summary>
    public string MetaAdArchiveId { get; private set; } = default!;

    public string AdLibraryUrl { get; private set; } = default!;

    public CreativeType CreativeType { get; private set; }

    public string? PrimaryText { get; private set; }

    public string? Headline { get; private set; }

    public string? Description { get; private set; }

    public string? CallToAction { get; private set; }

    /// <summary>
    /// Direct CDN URL to the creative asset at collection time. Meta CDN
    /// URLs can expire — see IMediaStorage abstraction (project §12) for
    /// caching this beyond the source's own retention window.
    /// </summary>
    public string? MediaUrl { get; private set; }

    public string? ThumbnailUrl { get; private set; }

    public string? LandingPageUrl { get; private set; }

    public DateOnly StartDate { get; private set; }

    /// <summary>
    /// Null while the ad is still active. Set from the source once Meta
    /// reports the ad as stopped.
    /// </summary>
    public DateOnly? EndDate { get; private set; }

    public AdStatus Status { get; private set; }

    public bool IsActive => Status == AdStatus.Active;

    public string? Country { get; private set; }

    public AdPlatform Platforms { get; private set; }

    /// <summary>
    /// Count of other active ads/variations observed for the same advertiser
    /// that are considered related to this creative (same copy/media family).
    /// This is the raw input to the Scale Proxy signal — see
    /// WinningScoreCalculator in the Application layer. Defaults to 1 (the
    /// ad counts as its own single variation) until variation detection is run.
    /// </summary>
    public int ActiveVariationCount { get; private set; } = 1;

    /// <summary>
    /// Most recently computed winning score (0-100). Null until the scoring
    /// service has evaluated this ad at least once. Recomputed on each
    /// collection pass, never mutated ad hoc.
    /// </summary>
    public decimal? WinningScore { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// Days the ad has been running, computed from StartDate through
    /// EndDate (or through today if still active). This is the primary
    /// observable signal driving the Winning Score (project §4).
    /// </summary>
    public int RunningDays
    {
        get
        {
            var effectiveEnd = EndDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var days = effectiveEnd.DayNumber - StartDate.DayNumber;
            return Math.Max(days, 0);
        }
    }

    private Ad() { }

    public Ad(
        Guid advertiserId,
        string metaAdArchiveId,
        string adLibraryUrl,
        CreativeType creativeType,
        DateOnly startDate,
        AdStatus status,
        AdPlatform platforms,
        string? country = null)
    {
        if (string.IsNullOrWhiteSpace(metaAdArchiveId))
            throw new ArgumentException("MetaAdArchiveId is required.", nameof(metaAdArchiveId));
        if (string.IsNullOrWhiteSpace(adLibraryUrl))
            throw new ArgumentException("AdLibraryUrl is required.", nameof(adLibraryUrl));

        Id = Guid.NewGuid();
        AdvertiserId = advertiserId;
        MetaAdArchiveId = metaAdArchiveId;
        AdLibraryUrl = adLibraryUrl;
        CreativeType = creativeType;
        StartDate = startDate;
        Status = status;
        Platforms = platforms;
        Country = country;

        var now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public void UpdateCreative(string? primaryText, string? headline, string? description, string? callToAction,
        string? mediaUrl, string? thumbnailUrl, string? landingPageUrl)
    {
        PrimaryText = primaryText;
        Headline = headline;
        Description = description;
        CallToAction = callToAction;
        MediaUrl = mediaUrl;
        ThumbnailUrl = thumbnailUrl;
        LandingPageUrl = landingPageUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(AdStatus status, DateOnly? endDate)
    {
        Status = status;
        EndDate = endDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetActiveVariationCount(int count)
    {
        if (count < 1)
            throw new ArgumentOutOfRangeException(nameof(count), "An ad always counts as at least one variation of itself.");

        ActiveVariationCount = count;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AttachToSearchJob(Guid searchJobId)
    {
        SearchJobId = searchJobId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Persists a freshly computed score. Called by the Application layer
    /// after invoking IWinningScoreCalculator — the entity itself does not
    /// know the scoring formula (kept in a dedicated, swappable service per
    /// project §4).
    /// </summary>
    public void ApplyWinningScore(decimal score)
    {
        if (score is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(score), "Winning score must be between 0 and 100.");

        WinningScore = score;
        UpdatedAt = DateTime.UtcNow;
    }
}

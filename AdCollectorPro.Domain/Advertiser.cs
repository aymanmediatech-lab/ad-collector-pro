namespace AdCollectorPro.Domain.Entities;

/// <summary>
/// A Meta (Facebook/Instagram) advertiser/page that has been resolved and
/// collected at least once. This is the aggregate root that Ads hang off of.
/// </summary>
public class Advertiser
{
    public Guid Id { get; private set; }

    /// <summary>
    /// Meta's canonical Page ID. This is the stable identifier the Input
    /// Resolver resolves down to, regardless of whether the user searched
    /// by page name, handle, or URL. Unique per advertiser.
    /// </summary>
    public string MetaPageId { get; private set; } = default!;

    public string PageName { get; private set; } = default!;

    public string? PageUrl { get; private set; }

    public string? InstagramHandle { get; private set; }

    /// <summary>
    /// Primary/most-observed country for this advertiser's ads. Nullable —
    /// not always resolvable from a single collection pass.
    /// </summary>
    public string? Country { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    private readonly List<Ad> _ads = new();
    public IReadOnlyCollection<Ad> Ads => _ads.AsReadOnly();

    // EF Core requires a parameterless constructor for materialization.
    private Advertiser() { }

    public Advertiser(string metaPageId, string pageName, string? pageUrl = null, string? instagramHandle = null, string? country = null)
    {
        if (string.IsNullOrWhiteSpace(metaPageId))
            throw new ArgumentException("MetaPageId is required.", nameof(metaPageId));
        if (string.IsNullOrWhiteSpace(pageName))
            throw new ArgumentException("PageName is required.", nameof(pageName));

        Id = Guid.NewGuid();
        MetaPageId = metaPageId;
        PageName = pageName;
        PageUrl = pageUrl;
        InstagramHandle = instagramHandle;
        Country = country;

        var now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public void UpdateProfile(string pageName, string? pageUrl, string? instagramHandle, string? country)
    {
        if (string.IsNullOrWhiteSpace(pageName))
            throw new ArgumentException("PageName is required.", nameof(pageName));

        PageName = pageName;
        PageUrl = pageUrl;
        InstagramHandle = instagramHandle;
        Country = country;
        UpdatedAt = DateTime.UtcNow;
    }
}

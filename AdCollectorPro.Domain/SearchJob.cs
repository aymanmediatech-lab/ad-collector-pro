using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Domain.Entities;

/// <summary>
/// Represents one user-initiated collection run: "resolve this page, go
/// collect its ads, score them, persist results." Modeled as a background
/// job (project §14) so the API never blocks on a long-running scrape.
/// </summary>
public class SearchJob
{
    public Guid Id { get; private set; }

    /// <summary>
    /// The raw text the user typed in (page name, handle, URL, or Page ID)
    /// before the Input Resolver processed it.
    /// </summary>
    public string RawInput { get; private set; } = default!;

    public SearchInputType InputType { get; private set; }

    /// <summary>
    /// Comma-joined ISO-3166 country codes this search was scoped to
    /// (project §3 "Filter ads based on... Country"), resolved from the
    /// frontend's Country Selector before the job was created. Empty means
    /// no country filter (global).
    /// </summary>
    public string CountryCodes { get; private set; } = string.Empty;

    /// <summary>
    /// Set once the Input Resolver successfully matches RawInput to a known
    /// or newly-created Advertiser. Null while pending/failed.
    /// </summary>
    public Guid? AdvertiserId { get; private set; }
    public Advertiser? Advertiser { get; private set; }

    public SearchJobStatus Status { get; private set; }

    public string? ErrorMessage { get; private set; }

    public int TotalAdsFound { get; private set; }

    /// <summary>
    /// Owning user, once authentication exists (project §14/§28 — auth is a
    /// later milestone). Nullable for now so the domain model doesn't need
    /// to change shape when auth lands.
    /// </summary>
    public Guid? RequestedByUserId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? StartedAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    private readonly List<Ad> _ads = new();
    public IReadOnlyCollection<Ad> Ads => _ads.AsReadOnly();

    private SearchJob() { }

    public SearchJob(string rawInput, SearchInputType inputType, IReadOnlyList<string>? countryCodes = null, Guid? requestedByUserId = null)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            throw new ArgumentException("RawInput is required.", nameof(rawInput));

        Id = Guid.NewGuid();
        RawInput = rawInput;
        InputType = inputType;
        CountryCodes = countryCodes is { Count: > 0 } ? string.Join(',', countryCodes) : string.Empty;
        RequestedByUserId = requestedByUserId;
        Status = SearchJobStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void Start()
    {
        if (Status != SearchJobStatus.Pending)
            throw new InvalidOperationException($"Cannot start a job in status {Status}.");

        Status = SearchJobStatus.Running;
        StartedAt = DateTime.UtcNow;
    }

    public void ResolveAdvertiser(Guid advertiserId)
    {
        AdvertiserId = advertiserId;
    }

    public void Complete(int totalAdsFound)
    {
        if (Status != SearchJobStatus.Running)
            throw new InvalidOperationException($"Cannot complete a job in status {Status}.");

        Status = SearchJobStatus.Completed;
        TotalAdsFound = totalAdsFound;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string errorMessage)
    {
        Status = SearchJobStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status is SearchJobStatus.Completed or SearchJobStatus.Failed)
            throw new InvalidOperationException($"Cannot cancel a job already in status {Status}.");

        Status = SearchJobStatus.Cancelled;
        CompletedAt = DateTime.UtcNow;
    }
}

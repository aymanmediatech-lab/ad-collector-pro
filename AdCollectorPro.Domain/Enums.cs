namespace AdCollectorPro.Domain.Enums;

/// <summary>
/// The physical format of the ad creative, as observed from Meta Ad Library.
/// </summary>
public enum CreativeType
{
    Unknown = 0,
    Image = 1,
    Video = 2,
    Carousel = 3,
    Text = 4
}

/// <summary>
/// Distribution surfaces an ad can run on. Flags-based because a single ad
/// commonly runs across multiple placements simultaneously.
/// </summary>
[Flags]
public enum AdPlatform
{
    None = 0,
    Facebook = 1 << 0,
    Instagram = 1 << 1,
    Messenger = 1 << 2,
    AudienceNetwork = 1 << 3,
    Threads = 1 << 4
}

/// <summary>
/// Observed activity status of an ad at last collection time.
/// Never inferred — set only from data actually returned by the provider.
/// </summary>
public enum AdStatus
{
    Unknown = 0,
    Active = 1,
    Inactive = 2
}

/// <summary>
/// Lifecycle state of a background collection/search job.
/// </summary>
public enum SearchJobStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    Cancelled = 4
}

/// <summary>
/// How the user's raw search input was interpreted by the Input Resolver
/// (see project §3 item 1 — page name, handle, URL, or Page ID).
/// </summary>
public enum SearchInputType
{
    Unknown = 0,
    PageName = 1,
    PageId = 2,
    FacebookUrl = 3,
    InstagramHandle = 4
}

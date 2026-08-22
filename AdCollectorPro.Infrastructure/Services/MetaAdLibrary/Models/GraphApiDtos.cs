using System.Text.Json.Serialization;

namespace AdCollectorPro.Infrastructure.Services.MetaAdLibrary.Models;

/// <summary>
/// Wire DTOs for Meta's official Graph API responses (Page node lookups and
/// the Ad Library Archive endpoint). Deliberately kept private to
/// Infrastructure -- the Application layer only ever sees the normalized
/// CollectedAd/CollectedAdvertiser models via IAdDataProvider.
/// </summary>
public sealed record GraphApiPageDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("link")] string? Link);

public sealed record AdArchiveResponseDto(
    [property: JsonPropertyName("data")] IReadOnlyList<AdArchiveNodeDto> Data,
    [property: JsonPropertyName("paging")] AdArchivePagingDto? Paging);

public sealed record AdArchivePagingDto(
    [property: JsonPropertyName("cursors")] AdArchiveCursorsDto? Cursors);

public sealed record AdArchiveCursorsDto(
    [property: JsonPropertyName("after")] string? After);

public sealed record AdArchiveNodeDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("page_id")] string? PageId,
    [property: JsonPropertyName("page_name")] string? PageName,
    [property: JsonPropertyName("ad_creative_bodies")] IReadOnlyList<string>? AdCreativeBodies,
    [property: JsonPropertyName("ad_creative_link_captions")] IReadOnlyList<string>? AdCreativeLinkCaptions,
    [property: JsonPropertyName("ad_creative_link_descriptions")] IReadOnlyList<string>? AdCreativeLinkDescriptions,
    [property: JsonPropertyName("ad_creative_link_titles")] IReadOnlyList<string>? AdCreativeLinkTitles,
    [property: JsonPropertyName("ad_delivery_start_time")] DateTimeOffset? AdDeliveryStartTime,
    [property: JsonPropertyName("ad_delivery_stop_time")] DateTimeOffset? AdDeliveryStopTime,
    [property: JsonPropertyName("ad_snapshot_url")] string? AdSnapshotUrl,
    [property: JsonPropertyName("publisher_platforms")] IReadOnlyList<string>? PublisherPlatforms);

public sealed record GraphApiErrorEnvelope(
    [property: JsonPropertyName("error")] GraphApiError? Error);

public sealed record GraphApiError(
    [property: JsonPropertyName("message")] string? Message,
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("code")] int? Code);

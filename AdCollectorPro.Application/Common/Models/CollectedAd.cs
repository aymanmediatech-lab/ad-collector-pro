using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Application.Common.Models;

/// <summary>
/// A single normalized ad as returned by an <see cref="Interfaces.IAdDataProvider"/>
/// implementation, before it has been persisted. Deliberately mirrors the
/// observable fields on the <c>Ad</c> domain entity (project §10) but stays
/// a plain, provider-agnostic DTO so mock/test providers don't need to
/// construct EF-tracked entities, and real providers don't need to know how
/// the domain model is shaped internally.
/// </summary>
public sealed record CollectedAd(
    string MetaAdArchiveId,
    string AdLibraryUrl,
    CreativeType CreativeType,
    DateOnly StartDate,
    AdStatus Status,
    AdPlatform Platforms,
    string? PrimaryText = null,
    string? Headline = null,
    string? Description = null,
    string? CallToAction = null,
    string? MediaUrl = null,
    string? ThumbnailUrl = null,
    string? LandingPageUrl = null,
    DateOnly? EndDate = null,
    string? Country = null,
    int ActiveVariationCount = 1);

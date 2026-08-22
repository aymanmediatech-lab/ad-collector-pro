namespace AdCollectorPro.Application.Common.Models;

/// <summary>
/// Result of resolving a raw user search input (page name, handle, URL, or
/// Page ID) down to a concrete Meta page, as returned by an
/// <see cref="Interfaces.IAdDataProvider"/> implementation. This is a plain
/// provider DTO, not the <c>Advertiser</c> domain entity — the collection
/// workflow in the Application layer maps it onto the entity so providers
/// never need to know about EF Core or persistence.
/// </summary>
public sealed record CollectedAdvertiser(
    string MetaPageId,
    string PageName,
    string? PageUrl,
    string? InstagramHandle,
    string? Country);

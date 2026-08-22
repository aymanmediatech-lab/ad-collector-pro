using AdCollectorPro.Application.Ads;

namespace AdCollectorPro.API.Endpoints;

/// <summary>REST endpoints for saving/unsaving creatives and media download (project §3 item 8, §13, item 2).</summary>
public static class AdEndpoints
{
    public static IEndpointRouteBuilder MapAdEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/ads").WithTags("Ads");

        group.MapPost("/{id:guid}/save", SaveAsync)
            .WithName("SaveAd")
            .WithSummary("Bookmarks an ad for later review. Idempotent.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}/save", UnsaveAsync)
            .WithName("UnsaveAd")
            .WithSummary("Removes an ad's bookmark. Idempotent.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/saved", GetSavedAsync)
            .WithName("GetSavedAds")
            .WithSummary("Lists all saved ads, most recently saved first.")
            .Produces<IReadOnlyList<SavedAdDto>>();

        group.MapGet("/{id:guid}/download", DownloadMediaAsync)
            .WithName("DownloadAdMedia")
            .WithSummary("Downloads an ad's creative media (video or image) as an attachment.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> SaveAsync(Guid id, ISavedCreativesService service, CancellationToken cancellationToken)
    {
        var found = await service.SaveAsync(id, cancellationToken);
        return found ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> UnsaveAsync(Guid id, ISavedCreativesService service, CancellationToken cancellationToken)
    {
        var found = await service.UnsaveAsync(id, cancellationToken);
        return found ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> GetSavedAsync(ISavedCreativesService service, CancellationToken cancellationToken)
    {
        var saved = await service.GetSavedAsync(cancellationToken);
        return Results.Ok(saved);
    }

    private static async Task<IResult> DownloadMediaAsync(Guid id, IAdMediaDownloadService service, CancellationToken cancellationToken)
    {
        var result = await service.DownloadAsync(id, cancellationToken);
        return result is null ? Results.NotFound() : Results.File(result.Content, result.ContentType, result.FileName);
    }
}

using System.Text;
using System.Text.Json;
using AdCollectorPro.Application.Searches;
using FluentValidation;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

namespace AdCollectorPro.API.Endpoints;

/// <summary>
/// REST endpoints for the search pipeline (project §13). Kept thin — all
/// business logic lives in ISearchOrchestrator/ISearchQueryService; this
/// file only does HTTP concerns (routing, status codes, validation results).
/// </summary>
public static class SearchEndpoints
{
    public static IEndpointRouteBuilder MapSearchEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/searches").WithTags("Searches");

        group.MapPost("/", CreateSearchAsync)
            .WithName("CreateSearch")
            .WithSummary("Starts a new ad collection search for a Meta page/advertiser.")
            .Produces<SearchJobDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}", GetSearchByIdAsync)
            .WithName("GetSearchById")
            .WithSummary("Gets the status and summary of a search job.")
            .Produces<SearchJobDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/{id:guid}/winning-ads", GetWinningAdsAsync)
            .WithName("GetWinningAds")
            .WithSummary("Gets the top potentially winning creatives found by a search, ranked by Winning Score.")
            .Produces<IReadOnlyList<WinningAdDto>>()
            .Produces(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}/export", ExportAsync)
            .WithName("ExportSearchResults")
            .WithSummary("Downloads every qualifying ad from a search as CSV or JSON.")
            .Produces(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();

        return app;
    }

    private static async Task<IResult> CreateSearchAsync(
        CreateSearchRequest request,
        IValidator<CreateSearchRequest> validator,
        ISearchOrchestrator orchestrator,
        ISearchQueryService queryService,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await orchestrator.ExecuteAsync(request.Query, request.CountryScope, request.ForceRefresh, cancellationToken);

        // The orchestrator always persists/resolves a job (Completed, Failed,
        // or a reused cache hit), so a missing lookup here means something
        // else deleted it mid-request.
        var job = await queryService.GetByIdAsync(result.SearchJobId, cancellationToken)
            ?? throw new InvalidOperationException($"Search job {result.SearchJobId} was not persisted.");

        // IsCached is a per-request fact (did *this* call skip the
        // provider?), not something stored on the SearchJob itself, so it's
        // layered onto the DTO here rather than in SearchQueryService.
        if (result.IsCached)
            job = job with { IsCached = true };

        return Results.CreatedAtRoute("GetSearchById", new { id = job.Id }, job);
    }

    private static async Task<IResult> GetSearchByIdAsync(
        Guid id,
        ISearchQueryService queryService,
        CancellationToken cancellationToken)
    {
        var job = await queryService.GetByIdAsync(id, cancellationToken);
        return job is not null ? Results.Ok(job) : Results.NotFound();
    }

    private static async Task<IResult> GetWinningAdsAsync(
        Guid id,
        ISearchQueryService queryService,
        CancellationToken cancellationToken,
        int top = 24,
        int minDays = 60,
        MediaTypeFilter mediaType = MediaTypeFilter.All,
        WinningAdsSortBy sortBy = WinningAdsSortBy.WinningScore)
    {
        var validation = ValidateFilters(top, minDays);
        if (validation is not null)
            return validation;

        var query = new WinningAdsQuery(top, minDays, mediaType, sortBy);
        var winningAds = await queryService.GetWinningAdsAsync(id, query, cancellationToken);
        return winningAds is not null ? Results.Ok(winningAds) : Results.NotFound();
    }

    private static IResult? ValidateFilters(int top, int minDays)
    {
        var errors = new Dictionary<string, string[]>();

        if (top is < 1 or > 100)
            errors["top"] = ["Must be between 1 and 100."];

        if (minDays < 0)
            errors["minDays"] = ["Cannot be negative."];

        return errors.Count > 0 ? Results.ValidationProblem(errors) : null;
    }

    /// <summary>
    /// Exports the ads matching the given filters (project §3 item 9) as a
    /// downloadable CSV or JSON file -- the same filter/sort shape as the
    /// dashboard view, so "export" always means "export what I'm looking
    /// at", not a separate hardcoded 60-day cutoff. Built in-memory rather
    /// than true chunked streaming -- simplest solution appropriate for the
    /// ad counts this MVP collects (project §14).
    /// </summary>
    private static async Task<IResult> ExportAsync(
        Guid id,
        ISearchQueryService queryService,
        IOptions<JsonOptions> jsonOptions,
        CancellationToken cancellationToken,
        string format = "csv",
        int minDays = 0,
        MediaTypeFilter mediaType = MediaTypeFilter.All,
        WinningAdsSortBy sortBy = WinningAdsSortBy.WinningScore)
    {
        if (!string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(format, "json", StringComparison.OrdinalIgnoreCase))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["format"] = ["Must be 'csv' or 'json'."]
            });
        }

        if (minDays < 0)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["minDays"] = ["Cannot be negative."]
            });
        }

        // No top-N cap for export -- "export my results" means everything
        // matching the filter, not just a curated grid page.
        var query = new WinningAdsQuery(Top: int.MaxValue, minDays, mediaType, sortBy);
        var winningAds = await queryService.GetWinningAdsAsync(id, query, cancellationToken);
        if (winningAds is null)
            return Results.NotFound();

        var fileNameBase = $"ad-collector-pro-{id}";

        if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
        {
            var csvBytes = Encoding.UTF8.GetBytes(WinningAdCsvWriter.Write(winningAds));
            return Results.File(csvBytes, "text/csv", $"{fileNameBase}.csv");
        }

        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(winningAds, jsonOptions.Value.SerializerOptions);
        return Results.File(jsonBytes, "application/json", $"{fileNameBase}.json");
    }
}

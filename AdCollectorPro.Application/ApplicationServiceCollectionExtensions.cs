using AdCollectorPro.Application.Ads;
using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Application.Searches;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AdCollectorPro.Application;

/// <summary>
/// DI wiring for the Application layer. Called from Program.cs as
/// builder.Services.AddApplication(builder.Configuration) so the API layer
/// stays thin and doesn't need to know Application's internal composition.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<WinningScoreOptions>()
            .Bind(configuration.GetSection(WinningScoreOptions.SectionName))
            .Validate(o => { o.Validate(); return true; }, "Invalid WinningScore configuration.")
            .ValidateOnStart();

        services.AddSingleton<IWinningScoreCalculator, WinningScoreCalculator>();

        // Smart caching / quota protection (project addendum): skip the
        // third-party provider entirely when a recent-enough completed
        // search already covers the same query + country scope.
        services.AddOptions<SearchCacheOptions>()
            .Bind(configuration.GetSection(SearchCacheOptions.SectionName))
            .Validate(o => { o.Validate(); return true; }, "Invalid SearchCache configuration.")
            .ValidateOnStart();

        // Search pipeline (project §3 items 1-6): orchestrator runs
        // resolve -> collect -> score -> persist end-to-end; query service
        // is the read side used by the GET endpoints.
        services.AddScoped<ISearchOrchestrator, SearchOrchestrator>();
        services.AddScoped<ISearchQueryService, SearchQueryService>();
        services.AddScoped<IValidator<CreateSearchRequest>, CreateSearchRequestValidator>();

        // Saved creatives (project §3 item 8).
        services.AddScoped<ISavedCreativesService, SavedCreativesService>();

        return services;
    }
}

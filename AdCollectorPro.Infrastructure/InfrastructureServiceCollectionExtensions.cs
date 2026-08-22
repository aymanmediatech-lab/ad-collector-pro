using System.Net.Http.Headers;
using AdCollectorPro.Application.Ads;
using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Infrastructure.Persistence;
using AdCollectorPro.Infrastructure.Persistence.Repositories;
using AdCollectorPro.Infrastructure.Services;
using AdCollectorPro.Infrastructure.Services.Apify;
using AdCollectorPro.Infrastructure.Services.MetaAdLibrary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace AdCollectorPro.Infrastructure;

/// <summary>
/// DI wiring for the Infrastructure layer. Called from Program.cs as
/// builder.Services.AddInfrastructure(builder.Configuration).
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Configuration key selecting the active IAdDataProvider: "Mock"
    /// (default, project §16 -- dev/tests must not depend on live Meta
    /// access) or "MetaAdLibrary" (project §8 -- the real, official
    /// provider). Toggle via appsettings.json / appsettings.Development.json
    /// / environment variables -- no code change required.
    /// </summary>
    private const string AdDataProviderKey = "AdDataProvider:Provider";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing 'DefaultConnection' connection string.");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(maxRetryCount: 3);
                sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            });

            // Never leak entity graph tracking traces / values in production logs.
#if DEBUG
            options.EnableSensitiveDataLogging();
#endif
        });

        AddAdDataProvider(services, configuration);

        // Persistence: one repository per aggregate root, plus a thin
        // Unit of Work so the search orchestrator commits everything it
        // touched in a single SaveChanges call (project §7/§17).
        services.AddScoped<IAdvertiserRepository, AdvertiserRepository>();
        services.AddScoped<ISearchJobRepository, SearchJobRepository>();
        services.AddScoped<IAdRepository, AdRepository>();
        services.AddScoped<ISavedCreativeRepository, SavedCreativeRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Media download (project item 2): always registered regardless of
        // which IAdDataProvider is active, since it fetches from whatever
        // MediaUrl is already persisted on the Ad, not from the provider.
        services.AddHttpClient<IAdMediaDownloadService, MediaDownloadService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("AdCollectorPro/1.0");
            })
            .AddStandardResilienceHandler(ConfigureResilience);

        // Register IMediaStorage implementations here once they exist, e.g.:
        // services.AddScoped<IMediaStorage, LocalFileStorage>();

        return services;
    }

    private static void AddAdDataProvider(IServiceCollection services, IConfiguration configuration)
    {
        var providerName = configuration[AdDataProviderKey];

        if (string.Equals(providerName, "MetaAdLibrary", StringComparison.OrdinalIgnoreCase))
        {
            services.AddOptions<MetaAdLibraryOptions>()
                .Bind(configuration.GetSection(MetaAdLibraryOptions.SectionName))
                .Validate(o => { o.Validate(); return true; }, "Invalid MetaAdLibrary configuration.")
                .ValidateOnStart();

            // Separate typed client for parsing public ad_snapshot_url
            // pages -- distinct base address/timeout from the Graph API
            // client below (project §8/§14: HttpClientFactory, retry,
            // timeouts, cancellation).
            services.AddHttpClient<MetaAdSnapshotEnricher>(client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(20);
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AdCollectorPro/1.0");
                })
                .AddStandardResilienceHandler(ConfigureResilience);

            services.AddHttpClient<IAdDataProvider, MetaAdLibraryProvider>((sp, client) =>
                {
                    var options = sp.GetRequiredService<IOptions<MetaAdLibraryOptions>>().Value;

                    client.BaseAddress = new Uri(options.GraphApiBaseUrl.TrimEnd('/') + "/");
                    client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);

                    // Token goes in the Authorization header, never the
                    // query string -- HttpClientFactory's default logging
                    // handler logs the request URI, and a query-string
                    // token would leak into logs (project §15).
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.AccessToken);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                })
                .AddStandardResilienceHandler(ConfigureResilience);
        }
        else if (string.Equals(providerName, "Apify", StringComparison.OrdinalIgnoreCase))
        {
            services.AddOptions<ApifyOptions>()
                .Bind(configuration.GetSection(ApifyOptions.SectionName))
                .Validate(o => { o.Validate(); return true; }, "Invalid Apify configuration.")
                .ValidateOnStart();

            services.AddHttpClient<IAdDataProvider, ApifyAdDataProvider>((sp, client) =>
                {
                    var options = sp.GetRequiredService<IOptions<ApifyOptions>>().Value;

                    client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");

                    // The outer HttpClient timeout must exceed the
                    // resilience handler's own TotalRequestTimeout below
                    // (330s: one retry of a 150s attempt, plus slack) --
                    // otherwise HttpClient aborts the call before the retry
                    // policy ever gets a chance to run.
                    client.Timeout = TimeSpan.FromSeconds(Math.Max(options.RequestTimeoutSeconds, 330));

                    // Token in the Authorization header, not the query
                    // string, for the same reason as MetaAdLibraryProvider
                    // (avoids leaking into HttpClientFactory's request-URI
                    // logs -- project §15).
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiToken);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                })
                .AddStandardResilienceHandler(options =>
                {
                    ConfigureResilience(options);

                    // An Apify actor run can legitimately take a couple of
                    // minutes and costs real money per run -- retry at most
                    // once (not the 3-attempt default tuned for Meta's
                    // quick, free Graph API calls), with timeouts sized to
                    // fit that one retry.
                    options.Retry.MaxRetryAttempts = 1;
                    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(150);
                    options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(300);
                    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(320);
                });
        }
        else
        {
            services.AddScoped<IAdDataProvider, MockAdDataProvider>();
        }
    }

    /// <summary>
    /// Retry with exponential backoff + jitter, a per-attempt timeout, and
    /// an overall request timeout (project item 4: resilience via
    /// Microsoft.Extensions.Http.Resilience). Deliberately conservative
    /// defaults -- Meta's Graph API rate-limits aggressively, so retrying
    /// too eagerly just burns the quota faster.
    /// </summary>
    private static void ConfigureResilience(HttpStandardResilienceOptions options)
    {
        options.Retry.MaxRetryAttempts = 3;
        options.Retry.BackoffType = DelayBackoffType.Exponential;
        options.Retry.UseJitter = true;
        options.Retry.Delay = TimeSpan.FromSeconds(1);

        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(15);
        options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(45);
    }
}

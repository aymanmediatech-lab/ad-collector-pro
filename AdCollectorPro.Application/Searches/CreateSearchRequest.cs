using FluentValidation;

namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Request to start a new ad collection search (project §3 item 1).
/// <see cref="Query"/> accepts a page name, handle, Facebook/Instagram URL,
/// or Page ID — see <see cref="SearchInputClassifier"/>.
/// <see cref="CountryScope"/> is the frontend's Country Selector value
/// (a single country code, "GCC", "GLOBAL", or omitted) — see
/// <see cref="CountryScopes"/>.
/// <see cref="ForceRefresh"/> bypasses the search cache (see
/// <see cref="SearchCacheOptions"/>) and always re-runs the third-party
/// provider, even if a recent completed search for the same query/scope
/// already exists.
/// </summary>
public sealed record CreateSearchRequest(string Query, string? CountryScope = null, bool ForceRefresh = false);

public sealed class CreateSearchRequestValidator : AbstractValidator<CreateSearchRequest>
{
    public CreateSearchRequestValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty().WithMessage("A page name, handle, URL, or Page ID is required.")
            .MaximumLength(512);

        RuleFor(x => x.CountryScope)
            .Must(CountryScopes.IsKnownSelectorValue)
            .WithMessage($"CountryScope must be one of: {string.Join(", ", CountryScopes.AllKnownSelectorValues)}.")
            .When(x => !string.IsNullOrWhiteSpace(x.CountryScope));
    }
}

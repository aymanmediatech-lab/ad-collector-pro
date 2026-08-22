using AdCollectorPro.Infrastructure.Services.Apify;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for ApifySearchUrlBuilder -- resolves a raw search input down
/// to the one URL passed to the Apify actor's "urls" input (project item 3).
/// </summary>
public class ApifySearchUrlBuilderTests
{
    [Fact]
    public void Build_UrlWithViewAllPageId_RebuildsACleanPageScopedUrl()
    {
        var result = ApifySearchUrlBuilder.Build(
            "https://www.facebook.com/ads/library/?id=123&view_all_page_id=785784997948128&country=US",
            "EG");

        result.Should().Contain("view_all_page_id=785784997948128");
        result.Should().Contain("country=EG");
        result.Should().StartWith("https://www.facebook.com/ads/library/?");
    }

    [Fact]
    public void Build_FacebookVanityUrl_ReturnsBarePageUrl()
    {
        var result = ApifySearchUrlBuilder.Build("https://www.facebook.com/ZapierApp", "EG");

        result.Should().Be("https://www.facebook.com/ZapierApp");
    }

    [Fact]
    public void Build_SingleTokenPageName_ReturnsBarePageUrl()
    {
        var result = ApifySearchUrlBuilder.Build("techgearhub", "EG");

        result.Should().Be("https://www.facebook.com/techgearhub");
    }

    [Fact]
    public void Build_MultiWordPageName_FallsBackToKeywordSearchUrl()
    {
        var result = ApifySearchUrlBuilder.Build("TechGear Hub", "EG");

        result.Should().StartWith("https://www.facebook.com/ads/library/?");
        result.Should().Contain("q=TechGear");
        result.Should().Contain("country=EG");
    }

    [Fact]
    public void Build_GlobalScope_UsesAllAsCountry()
    {
        var result = ApifySearchUrlBuilder.Build("TechGear Hub", "ALL");

        result.Should().Contain("country=ALL");
    }
}

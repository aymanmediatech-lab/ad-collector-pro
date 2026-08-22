using AdCollectorPro.Application.Searches;
using AdCollectorPro.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for WinningAdCsvWriter (project §3 item 9). Focused on the
/// quoting/escaping edge cases -- ad copy routinely contains commas,
/// quotes, and newlines, so getting RFC 4180 escaping wrong would silently
/// corrupt every export.
/// </summary>
public class WinningAdCsvWriterTests
{
    private static WinningAdDto CreateAd(
        string? primaryText = "Great ad copy.",
        string? headline = "Headline",
        decimal winningScore = 79.66m) => new(
        Id: Guid.NewGuid(),
        MetaAdArchiveId: "mock-ad-0001",
        AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0001",
        CreativeType: CreativeType.Video,
        PrimaryText: primaryText,
        Headline: headline,
        Description: null,
        CallToAction: "Shop Now",
        MediaUrl: "https://cdn.example.com/ad.mp4",
        ThumbnailUrl: null,
        LandingPageUrl: "https://example.com",
        Country: "US",
        Platforms: AdPlatform.Facebook | AdPlatform.Instagram,
        StartDate: new DateOnly(2026, 3, 27),
        EndDate: null,
        IsActive: true,
        RunningDays: 143,
        ActiveVariationCount: 12,
        WinningScore: winningScore,
        DurationScore: 79.44m,
        ScaleProxyScore: 80.0m,
        Signals: ["Long-running: active for 143 days."],
        IsSaved: false);

    [Fact]
    public void Write_NoAds_ProducesOnlyHeaderRow()
    {
        var csv = WinningAdCsvWriter.Write([]);

        var lines = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        lines.Should().ContainSingle();
        lines[0].Should().StartWith("AdId,MetaAdArchiveId");
    }

    [Fact]
    public void Write_PlainFields_AreNotQuoted()
    {
        var csv = WinningAdCsvWriter.Write([CreateAd()]);

        csv.Should().Contain("Headline");
        csv.Should().NotContain("\"Headline\"");
    }

    [Fact]
    public void Write_FieldContainingComma_IsQuoted()
    {
        var csv = WinningAdCsvWriter.Write([CreateAd(primaryText: "Buy one, get one free")]);

        csv.Should().Contain("\"Buy one, get one free\"");
    }

    [Fact]
    public void Write_FieldContainingDoubleQuote_IsQuotedAndEscaped()
    {
        var csv = WinningAdCsvWriter.Write([CreateAd(primaryText: "The \"best\" charger")]);

        csv.Should().Contain("\"The \"\"best\"\" charger\"");
    }

    [Fact]
    public void Write_FieldContainingNewline_IsQuoted()
    {
        var csv = WinningAdCsvWriter.Write([CreateAd(primaryText: "Line one\nLine two")]);

        csv.Should().Contain("\"Line one\nLine two\"");
    }

    [Fact]
    public void Write_NullOptionalFields_RenderAsEmptyNotLiteralNull()
    {
        var csv = WinningAdCsvWriter.Write([CreateAd(headline: null)]);

        csv.Should().NotContain("null", "null strings must never leak into exported data");
    }

    [Fact]
    public void Write_MultipleAds_OneDataRowPerAd()
    {
        var csv = WinningAdCsvWriter.Write([CreateAd(), CreateAd()]);

        var lines = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        lines.Should().HaveCount(3); // header + 2 rows
    }
}

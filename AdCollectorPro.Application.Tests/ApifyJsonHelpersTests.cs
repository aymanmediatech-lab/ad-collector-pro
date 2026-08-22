using System.Text.Json;
using AdCollectorPro.Infrastructure.Services.Apify;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for ApifyJsonHelpers -- the defensive, multi-candidate field
/// extraction the Apify provider relies on since actor schemas vary by
/// author (see ApifyAdDataProvider class remarks). Pure/deterministic, so
/// testable without a live Apify run.
/// </summary>
public class ApifyJsonHelpersTests
{
    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    [Fact]
    public void GetFirstString_FlatField_FirstMatchingCandidateWins()
    {
        var item = Parse("""{ "page_id": "123", "pageId": "456" }""");

        var result = ApifyJsonHelpers.GetFirstString(item, "pageId", "page_id");

        result.Should().Be("456");
    }

    [Fact]
    public void GetFirstString_SkipsMissingCandidatesUntilOneMatches()
    {
        var item = Parse("""{ "page_id": "123" }""");

        var result = ApifyJsonHelpers.GetFirstString(item, "pageId", "page_id", "snapshot.page_id");

        result.Should().Be("123");
    }

    [Fact]
    public void GetFirstString_NestedDottedPath_Resolves()
    {
        var item = Parse("""{ "snapshot": { "body": { "text": "Buy now" } } }""");

        var result = ApifyJsonHelpers.GetFirstString(item, "body", "snapshot.body.text");

        result.Should().Be("Buy now");
    }

    [Fact]
    public void GetFirstString_NoCandidateMatches_ReturnsNull()
    {
        var item = Parse("""{ "unrelated": "value" }""");

        var result = ApifyJsonHelpers.GetFirstString(item, "body", "text");

        result.Should().BeNull();
    }

    [Fact]
    public void GetFirstString_EmptyStringField_TreatedAsMissing()
    {
        var item = Parse("""{ "body": "", "text": "fallback" }""");

        var result = ApifyJsonHelpers.GetFirstString(item, "body", "text");

        result.Should().Be("fallback");
    }

    [Fact]
    public void GetFirstStringArray_ReturnsFirstNonEmptyArray()
    {
        var item = Parse("""{ "publisher_platform": [], "platforms": ["FACEBOOK", "INSTAGRAM"] }""");

        var result = ApifyJsonHelpers.GetFirstStringArray(item, "publisher_platform", "platforms");

        result.Should().BeEquivalentTo(["FACEBOOK", "INSTAGRAM"]);
    }

    [Fact]
    public void GetFirstFromObjectArray_FindsPropertyOnFirstMatchingElement()
    {
        var item = Parse("""
            {
              "videos": [
                { "video_sd_url": "https://example.com/sd.mp4" },
                { "video_hd_url": "https://example.com/hd.mp4" }
              ]
            }
            """);

        var result = ApifyJsonHelpers.GetFirstFromObjectArray(item, "videos", "video_hd_url", "video_sd_url");

        // First element only has video_sd_url under the "video_hd_url" search,
        // so it falls through to checking video_sd_url on that same element.
        result.Should().Be("https://example.com/sd.mp4");
    }

    [Fact]
    public void GetFirstFromObjectArray_MissingArray_ReturnsNull()
    {
        var item = Parse("""{ "images": [] }""");

        var result = ApifyJsonHelpers.GetFirstFromObjectArray(item, "videos", "video_hd_url");

        result.Should().BeNull();
    }

    [Fact]
    public void GetFirstBool_ReadsTrueAndFalse()
    {
        var item = Parse("""{ "isActive": false }""");

        ApifyJsonHelpers.GetFirstBool(item, "is_active", "isActive").Should().Be(false);
    }

    [Fact]
    public void GetFirstInt_ReadsNumericField()
    {
        var item = Parse("""{ "collationCount": 7 }""");

        ApifyJsonHelpers.GetFirstInt(item, "collation_count", "collationCount").Should().Be(7);
    }

    [Fact]
    public void GetFirstInt_NonNumericField_ReturnsNull()
    {
        var item = Parse("""{ "collationCount": "seven" }""");

        ApifyJsonHelpers.GetFirstInt(item, "collationCount").Should().BeNull();
    }

    // --- GetFirstDate: regression coverage for a real bug -- this actor
    // reports start_date/end_date as JSON *numbers* (Unix seconds), which
    // GetFirstString silently skipped (wrong ValueKind), collapsing every
    // ad's StartDate to "today" until this was caught against live data.

    [Fact]
    public void GetFirstDate_UnixSecondsAsJsonNumber_ParsesCorrectly()
    {
        // 1784098800 == 2026-07-15T07:00:00Z, matching a real Apify response.
        var item = Parse("""{ "start_date": 1784098800 }""");

        var result = ApifyJsonHelpers.GetFirstDate(item, "start_date", "startDate");

        result.Should().Be(new DateOnly(2026, 7, 15));
    }

    [Fact]
    public void GetFirstDate_UnixSecondsAsJsonString_AlsoParses()
    {
        var item = Parse("""{ "start_date": "1784098800" }""");

        var result = ApifyJsonHelpers.GetFirstDate(item, "start_date");

        result.Should().Be(new DateOnly(2026, 7, 15));
    }

    [Fact]
    public void GetFirstDate_IsoStringField_Parses()
    {
        var item = Parse("""{ "startDateFormatted": "2026-07-15T00:00:00Z" }""");

        var result = ApifyJsonHelpers.GetFirstDate(item, "start_date", "startDateFormatted");

        result.Should().Be(new DateOnly(2026, 7, 15));
    }

    [Fact]
    public void GetFirstDate_NoCandidateMatches_ReturnsNull()
    {
        var item = Parse("""{ "unrelated": 1 }""");

        ApifyJsonHelpers.GetFirstDate(item, "start_date", "startDate").Should().BeNull();
    }

    // --- Regression: the "page exists but has zero ads" response shape,
    // confirmed live -- { "error": "Ads not found", "pageInfo": { "page_id": ... } }
    // instead of a normal ad item. The page id only lives under
    // "pageInfo.page_id" here, not the usual top-level "page_id".

    [Fact]
    public void GetFirstString_AdsNotFoundShape_ResolvesPageIdFromPageInfo()
    {
        var item = Parse("""
            {
              "error": "Ads not found",
              "errorCode": "ADS_NOT_FOUND",
              "url": "https://www.facebook.com/talabat",
              "pageInfo": { "page_id": "116079898419135" }
            }
            """);

        var result = ApifyJsonHelpers.GetFirstString(item, "page_id", "pageId", "snapshot.page_id", "page_profile_id", "pageInfo.page_id");

        result.Should().Be("116079898419135");
    }

    [Fact]
    public void GetFirstString_AdsNotFoundShape_HasNoAdArchiveId()
    {
        var item = Parse("""
            {
              "error": "Ads not found",
              "pageInfo": { "page_id": "116079898419135" }
            }
            """);

        // Confirms this item is correctly droppable as an "ad" (MapAd
        // returns null when no archive id is found) while still being
        // resolvable as a valid advertiser via pageInfo.page_id above.
        var result = ApifyJsonHelpers.GetFirstString(item, "ad_archive_id", "adArchiveID", "adArchiveId", "archiveId", "id", "adId");

        result.Should().BeNull();
    }
}

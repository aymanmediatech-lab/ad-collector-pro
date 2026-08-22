using AdCollectorPro.Infrastructure.Services.MetaAdLibrary;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for MetaPageInputResolver -- the "page name, handle, URL, or
/// Page ID" classification (project §3 item 1) that decides whether
/// MetaAdLibraryProvider can call the Graph API directly or must fall back
/// to an Ad Library text search. Pure/deterministic, so it's tested without
/// any network dependency (project §16).
/// </summary>
public class MetaPageInputResolverTests
{
    [Theory]
    [InlineData("https://www.facebook.com/profile.php?id=100012345678", "100012345678")]
    [InlineData("https://facebook.com/profile.php?id=100012345678", "100012345678")]
    public void Resolve_FacebookProfileIdUrl_ReturnsPageId(string input, string expectedValue)
    {
        var result = MetaPageInputResolver.Resolve(input);

        result.Kind.Should().Be(MetaInputKind.PageId);
        result.Value.Should().Be(expectedValue);
    }

    [Theory]
    [InlineData("https://www.facebook.com/techgearhub", "techgearhub")]
    [InlineData("https://www.facebook.com/techgearhub/", "techgearhub")]
    [InlineData("http://facebook.com/TechGearHub", "TechGearHub")]
    public void Resolve_FacebookVanityUrl_ReturnsUsername(string input, string expectedValue)
    {
        var result = MetaPageInputResolver.Resolve(input);

        result.Kind.Should().Be(MetaInputKind.Username);
        result.Value.Should().Be(expectedValue);
    }

    [Fact]
    public void Resolve_FacebookUrlWithNumericVanityName_ReturnsPageId()
    {
        var result = MetaPageInputResolver.Resolve("https://www.facebook.com/100012345678");

        result.Kind.Should().Be(MetaInputKind.PageId);
        result.Value.Should().Be("100012345678");
    }

    [Theory]
    [InlineData("https://www.instagram.com/techgearhub", "techgearhub")]
    [InlineData("https://instagram.com/techgearhub/", "techgearhub")]
    public void Resolve_InstagramUrl_ReturnsSearchTermWithJustTheHandle(string input, string expectedValue)
    {
        var result = MetaPageInputResolver.Resolve(input);

        result.Kind.Should().Be(MetaInputKind.SearchTerm);
        result.Value.Should().Be(expectedValue);
    }

    [Fact]
    public void Resolve_AtHandle_ReturnsSearchTermWithoutAtSign()
    {
        var result = MetaPageInputResolver.Resolve("@techgearhub");

        result.Kind.Should().Be(MetaInputKind.SearchTerm);
        result.Value.Should().Be("techgearhub");
    }

    [Fact]
    public void Resolve_MultiWordPageName_ReturnsSearchTerm()
    {
        var result = MetaPageInputResolver.Resolve("TechGear Hub");

        result.Kind.Should().Be(MetaInputKind.SearchTerm);
        result.Value.Should().Be("TechGear Hub");
    }

    [Fact]
    public void Resolve_LongNumericString_ReturnsPageId()
    {
        var result = MetaPageInputResolver.Resolve("100012345678901");

        result.Kind.Should().Be(MetaInputKind.PageId);
        result.Value.Should().Be("100012345678901");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345")]
    public void Resolve_ShortNumericString_TreatedAsUsernameNotPageId(string input)
    {
        // Real Meta Page IDs are long; a short digit string is more likely
        // a typo than a genuine Page ID, so it's not special-cased.
        var result = MetaPageInputResolver.Resolve(input);

        result.Kind.Should().Be(MetaInputKind.Username);
        result.Value.Should().Be(input);
    }

    [Fact]
    public void Resolve_SingleTokenPageName_ReturnsUsername()
    {
        var result = MetaPageInputResolver.Resolve("techgearhub");

        result.Kind.Should().Be(MetaInputKind.Username);
        result.Value.Should().Be("techgearhub");
    }

    [Fact]
    public void Resolve_TrimsWhitespace()
    {
        var result = MetaPageInputResolver.Resolve("  techgearhub  ");

        result.Value.Should().Be("techgearhub");
    }
}

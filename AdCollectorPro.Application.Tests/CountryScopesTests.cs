using AdCollectorPro.Application.Searches;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>Unit tests for CountryScopes -- the Country Selector's server-side resolution logic.</summary>
public class CountryScopesTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_NoScope_ReturnsDefaultCountries(string? scope)
    {
        var result = CountryScopes.Resolve(scope);

        result.Should().BeEquivalentTo(new[] { "EG", "SA", "AE" });
    }

    [Fact]
    public void Resolve_Global_ReturnsEmptyList()
    {
        var result = CountryScopes.Resolve("GLOBAL");

        result.Should().BeEmpty();
    }

    [Theory]
    [InlineData("global")]
    [InlineData("Global")]
    public void Resolve_GlobalIsCaseInsensitive(string scope)
    {
        CountryScopes.Resolve(scope).Should().BeEmpty();
    }

    [Fact]
    public void Resolve_Gcc_ReturnsAllSixGccCountries()
    {
        var result = CountryScopes.Resolve("GCC");

        result.Should().BeEquivalentTo(new[] { "SA", "AE", "KW", "QA", "BH", "OM" });
    }

    [Fact]
    public void Resolve_SingleCountryCode_ReturnsJustThatCountry()
    {
        var result = CountryScopes.Resolve("eg");

        result.Should().BeEquivalentTo(new[] { "EG" });
    }

    [Theory]
    [InlineData("EG", true)]
    [InlineData("gcc", true)]
    [InlineData("GLOBAL", true)]
    [InlineData("XX", false)]
    [InlineData("", false)]
    public void IsKnownSelectorValue_ValidatesAgainstTheKnownSet(string value, bool expected)
    {
        CountryScopes.IsKnownSelectorValue(value).Should().Be(expected);
    }
}

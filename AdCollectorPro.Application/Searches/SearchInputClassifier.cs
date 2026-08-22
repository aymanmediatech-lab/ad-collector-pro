using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Lightweight classifier for the "page name, handle, URL, or Page ID" raw
/// search input described in project §3 item 1. Purely a display/labeling
/// concern — actual resolution against Meta is entirely delegated to
/// <see cref="Common.Interfaces.IAdDataProvider.ResolveAdvertiserAsync"/>,
/// which must accept any of these forms regardless of how it's classified.
/// </summary>
public static class SearchInputClassifier
{
    public static SearchInputType Classify(string rawInput)
    {
        var trimmed = rawInput.Trim();

        if (trimmed.Contains("facebook.com", StringComparison.OrdinalIgnoreCase))
            return SearchInputType.FacebookUrl;

        if (trimmed.Contains("instagram.com", StringComparison.OrdinalIgnoreCase) || trimmed.StartsWith('@'))
            return SearchInputType.InstagramHandle;

        // Meta Page IDs are long numeric strings; short numeric input is
        // more likely a typo than a real Page ID, so fall through to PageName.
        if (trimmed.Length >= 6 && trimmed.All(char.IsDigit))
            return SearchInputType.PageId;

        return SearchInputType.PageName;
    }
}

using System.Globalization;
using System.Text;

namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Flattens WinningAdDto results into RFC 4180-ish CSV for export (project
/// §3 item 9). Pure string generation -- no I/O -- so it's trivial to unit
/// test independent of the API/streaming concern.
/// </summary>
public static class WinningAdCsvWriter
{
    private static readonly string[] Headers =
    [
        "AdId", "MetaAdArchiveId", "AdLibraryUrl", "CreativeType", "Headline", "PrimaryText", "Description",
        "CallToAction", "MediaUrl", "LandingPageUrl", "Country", "Platforms", "StartDate", "EndDate", "IsActive",
        "RunningDays", "ActiveVariationCount", "WinningScore", "DurationScore", "ScaleProxyScore", "IsSaved"
    ];

    public static string Write(IReadOnlyList<WinningAdDto> ads)
    {
        var sb = new StringBuilder();
        sb.Append(string.Join(',', Headers)).Append("\r\n");

        foreach (var ad in ads)
        {
            string[] fields =
            [
                ad.Id.ToString(),
                ad.MetaAdArchiveId,
                ad.AdLibraryUrl,
                ad.CreativeType.ToString(),
                ad.Headline ?? "",
                ad.PrimaryText ?? "",
                ad.Description ?? "",
                ad.CallToAction ?? "",
                ad.MediaUrl ?? "",
                ad.LandingPageUrl ?? "",
                ad.Country ?? "",
                ad.Platforms.ToString(),
                ad.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ad.EndDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                ad.IsActive.ToString(),
                ad.RunningDays.ToString(CultureInfo.InvariantCulture),
                ad.ActiveVariationCount.ToString(CultureInfo.InvariantCulture),
                ad.WinningScore.ToString(CultureInfo.InvariantCulture),
                ad.DurationScore.ToString(CultureInfo.InvariantCulture),
                ad.ScaleProxyScore.ToString(CultureInfo.InvariantCulture),
                ad.IsSaved.ToString(),
            ];

            sb.Append(string.Join(',', fields.Select(Escape))).Append("\r\n");
        }

        return sb.ToString();
    }

    /// <summary>Quotes a field only when it needs it (contains a comma, quote, or newline) -- keeps plain fields readable.</summary>
    private static string Escape(string value)
    {
        if (value.IndexOfAny([',', '"', '\n', '\r']) < 0)
            return value;

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}

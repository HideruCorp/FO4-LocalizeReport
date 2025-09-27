using LocalizeReport.Domain.Entities;

namespace LocalizeReport.Domain.ValueObjects;

public sealed class ContentScanResult
{
    public ContentScanResult(IReadOnlyList<UntranslatedItem> items, ReportStatistics statistics)
    {
        Items = items;
        Statistics = statistics;
    }

    public IReadOnlyList<UntranslatedItem> Items { get; }
    public ReportStatistics Statistics { get; }
}
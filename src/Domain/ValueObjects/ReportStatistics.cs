namespace LocalizeReport.Domain.ValueObjects;

public sealed class ReportStatistics
{
    public ReportStatistics(
        int totalItems,
        IReadOnlyList<StatisticRow> mods,
        IReadOnlyList<StatisticRow> contentTypes)
    {
        TotalItems = totalItems;
        Mods = mods;
        ContentTypes = contentTypes;
    }

    public int TotalItems { get; }
    public IReadOnlyList<StatisticRow> Mods { get; }
    public IReadOnlyList<StatisticRow> ContentTypes { get; }

    public int UniqueMods => Mods.Count;
    public int UniqueContentTypes => ContentTypes.Count;
}

public sealed class StatisticRow
{
    public StatisticRow(string key, int count)
    {
        Key = key;
        Count = count;
    }

    public string Key { get; }
    public int Count { get; }
}
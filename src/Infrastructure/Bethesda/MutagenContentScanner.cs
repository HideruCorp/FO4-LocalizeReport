using LocalizeReport.Domain.Contracts;
using LocalizeReport.Domain.Entities;
using LocalizeReport.Domain.ValueObjects;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Fallout4;
using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Strings;

namespace LocalizeReport.Infrastructure.Bethesda;

public sealed class MutagenContentScanner : IContentScanner
{
    private readonly ITranslationEvaluator _translationEvaluator;
    private readonly IEncodingInspector _encodingInspector;

    public MutagenContentScanner(
        ITranslationEvaluator translationEvaluator,
        IEncodingInspector encodingInspector)
    {
        _translationEvaluator = translationEvaluator;
        _encodingInspector = encodingInspector;
    }

    public ContentScanResult Scan(IFallout4Environment environment)
    {
        var items = CollectUntranslatedItems(environment);
        var statistics = BuildStatistics(items);

        return new ContentScanResult(items, statistics);
    }

    private IReadOnlyList<UntranslatedItem> CollectUntranslatedItems(IFallout4Environment environment)
    {
        var items = new List<UntranslatedItem>();

        var contexts = environment.LoadOrder.PriorityOrder.IItem()
            .WinningContextOverrides(environment.LinkCache)
            .Where(IsCandidateForReport)
            .DistinctBy(context => context.ModKey);

        foreach (var context in contexts)
        {
            if (context.Record is not ITranslatedNamedGetter named)
            {
                continue;
            }

            string nameCandidate = named.Name?.Lookup(Language.Russian) ?? named.Name?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(nameCandidate))
            {
                continue;
            }

            var normalization = _encodingInspector.Normalize(nameCandidate, includeLogs: true);
            string finalName = normalization.Value;
            if (string.IsNullOrEmpty(finalName))
            {
                continue;
            }

            var variants = CollectVariants(context, environment);
            var item = new UntranslatedItem(
                name: finalName,
                editorId: context.Record.EditorID ?? "N/A",
                formKey: context.Record.FormKey.ToString(),
                modKey: context.ModKey.ToString(),
                contentType: context.Record.Type.Name,
                hadEncodingArtifacts: normalization.HadArtifacts,
                decodeLogs: normalization.Logs,
                variants: variants);

            items.Add(item);
        }

        return items;
    }

    private bool IsCandidateForReport(IItemModContext context)
    {
        if (context.ModKey == "Fallout4.esm")
        {
            return false;
        }

        if (context.Record is not ITranslatedNamedGetter translatedNamed)
        {
            return false;
        }

        if (ShouldExcludeRecord(context.Record))
        {
            return false;
        }

        return !_translationEvaluator.IsTranslated(translatedNamed.Name);
    }

    private static bool ShouldExcludeRecord(IItemGetter record)
    {
        return record switch
        {
            IWeapon weapon => weapon.MajorFlags.HasFlag(Weapon.MajorFlag.NonPlayable),
            IObjectTemplateGetter<Weapon.Property> template => template.IsEditorOnly,
            _ => false
        };
    }

    private IReadOnlyList<VariantEntry> CollectVariants(
        IItemModContext context,
        IFallout4Environment environment)
    {
        var variants = new List<VariantEntry>();

        var priorityRecords = context.Record.FormKey
            .ToLinkGetter<IItemGetter>()
            .ResolveAllSimpleContexts(environment.LinkCache)
            .ToList();

        if (priorityRecords.Count <= 1)
        {
            return variants;
        }

        foreach (var priorityContext in priorityRecords)
        {
            if (priorityContext.Record is not ITranslatedNamedGetter translatedNamed)
            {
                continue;
            }

            string nameCandidate = translatedNamed.Name?.Lookup(Language.Russian) ?? translatedNamed.Name?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(nameCandidate))
            {
                continue;
            }

            var normalized = _encodingInspector.Normalize(nameCandidate, includeLogs: false);
            string variantName = normalized.Value;
            if (string.IsNullOrEmpty(variantName))
            {
                continue;
            }

            variants.Add(new VariantEntry(
                name: variantName,
                modKey: priorityContext.ModKey.ToString(),
                editorId: priorityContext.Record.EditorID ?? "N/A"));
        }

        return variants;
    }

    private static ReportStatistics BuildStatistics(IReadOnlyList<UntranslatedItem> items)
    {
        var mods = items
            .GroupBy(item => item.ModKey)
            .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => new StatisticRow(group.Key, group.Count()))
            .ToList();

        var contentTypes = items
            .GroupBy(item => item.ContentType)
            .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => new StatisticRow(group.Key, group.Count()))
            .ToList();

        return new ReportStatistics(
            totalItems: items.Count,
            mods: mods,
            contentTypes: contentTypes);
    }
}

using System.Text;
using LocalizeReport.Domain.Contracts;
using LocalizeReport.Domain.Entities;
using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Reporting.Markdown;

public sealed class MarkdownReportBuilder : IReportBuilder
{
    private readonly IMarkdownSanitizer _markdownSanitizer;

    public MarkdownReportBuilder(IMarkdownSanitizer markdownSanitizer)
    {
        _markdownSanitizer = markdownSanitizer;
    }

    public ReportDocument Build(ContentScanResult result, ReportContext context)
    {
        var builder = new StringBuilder();

        AppendHeader(builder, context);
        AppendSummary(builder, result.Statistics);
        AppendItems(builder, result.Items);
        AppendRecommendations(builder, result.Statistics);

        string content = builder.ToString();
        return new ReportDocument(
            Path: context.ReportPath,
            Content: content,
            Encoding: context.Encoding,
            OpenAfterSave: context.OpenAfterSave);
    }

    private static void AppendHeader(StringBuilder builder, ReportContext context)
    {
        builder.AppendLine("# Проверка на непереведенные элементы контента");
        builder.AppendLine();
        builder.AppendLine($"**Дата генерации:** {context.GeneratedAt:dd.MM.yyyy HH:mm:ss}");
        builder.AppendLine();
        builder.AppendLine("## Содержание");
        builder.AppendLine();
        builder.AppendLine("- [Сводная статистика](#сводная-статистика)");
        builder.AppendLine("- [Реестр контента](#реестр-контента)");
        builder.AppendLine("- [Рекомендации](#рекомендации)");
        builder.AppendLine();
    }

    private static void AppendSummary(StringBuilder builder, ReportStatistics statistics)
    {
        builder.AppendLine("## Сводная статистика");
        builder.AppendLine();
        builder.AppendLine($"- **Всего элементов:** {statistics.TotalItems}");
        builder.AppendLine($"- **Модов с непереведенными элементами:** {statistics.UniqueMods}");
        builder.AppendLine($"- **Типов контента:** {statistics.UniqueContentTypes}");
        builder.AppendLine();
        builder.AppendLine("| Мод | Количество элементов |");
        builder.AppendLine("|-----|-------------------|");
        foreach (var mod in statistics.Mods)
        {
            builder.AppendLine($"| {mod.Key} | {mod.Count} |");
        }

        builder.AppendLine();
        builder.AppendLine("| Тип контента | Количество элементов |");
        builder.AppendLine("|-------------|-------------------|");
        foreach (var type in statistics.ContentTypes)
        {
            builder.AppendLine($"| {type.Key} | {type.Count} |");
        }

        builder.AppendLine();
    }

    private void AppendItems(StringBuilder builder, IReadOnlyList<UntranslatedItem> items)
    {
        builder.AppendLine("## Реестр контента");
        builder.AppendLine();

        var mods = items
            .GroupBy(item => item.ModKey)
            .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase);

        foreach (var modGroup in mods)
        {
            builder.AppendLine($"### {modGroup.Key}");
            builder.AppendLine();

            var contentTypes = modGroup
                .GroupBy(item => item.ContentType)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase);

            foreach (var typeGroup in contentTypes)
            {
                IReadOnlyList<UntranslatedItem> groupItems = typeGroup
                    .OrderBy(item => item.EditorId, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(item => item.FormKey, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                builder.AppendLine($"#### {typeGroup.Key} ({groupItems.Count} элементов)");
                builder.AppendLine();

                foreach (var item in groupItems)
                {
                    AppendItemBlock(builder, item);
                }

                builder.AppendLine();
            }

            builder.AppendLine();
        }
    }

    private void AppendItemBlock(StringBuilder builder, UntranslatedItem item)
    {
        string safeName = _markdownSanitizer.EscapeTableCell(item.Name);

        builder.AppendLine($"> | Название элемента | **{safeName}** |");
        builder.AppendLine("> |------------------|------------|");
        builder.AppendLine($"> | ID | `{item.EditorId}` |");
        builder.AppendLine($"> | FormKey | {item.FormKey} |");
        builder.AppendLine();

        if (item.HasEncodingArtifacts && item.DecodeLogs.Count > 0)
        {
            builder.AppendLine("**Логи декодирования:**");
            builder.AppendLine("```text");
            foreach (string log in item.DecodeLogs)
            {
                builder.AppendLine(log);
            }

            builder.AppendLine("```");
            builder.AppendLine();
        }

        if (item.Variants.Count > 0)
        {
            builder.AppendLine("| № | Альтернативные варианты | Мод |");
            builder.AppendLine("|---|----------------------|-----|");

            for (int index = 0; index < item.Variants.Count; index++)
            {
                VariantEntry variant = item.Variants[index];
                string safeVariantName = _markdownSanitizer.EscapeTableCell(variant.Name);
                builder.AppendLine($"| {index} | {safeVariantName} | `{variant.ModKey}` |");
            }

            builder.AppendLine();
        }
    }

    private static void AppendRecommendations(StringBuilder builder, ReportStatistics statistics)
    {
        builder.AppendLine("## Рекомендации");
        builder.AppendLine();
        builder.AppendLine("1. **Приоритетные моды для перевода:**");

        foreach (var mod in statistics.Mods
                     .OrderByDescending(row => row.Count)
                     .Take(3))
        {
            builder.AppendLine($"   - {mod.Key} ({mod.Count} элементов)");
        }

        builder.AppendLine();
        builder.AppendLine("2. **Типы контента, требующие внимания:**");

        foreach (var contentType in statistics.ContentTypes
                     .OrderByDescending(row => row.Count)
                     .Take(3))
        {
            builder.AppendLine($"   - {contentType.Key} ({contentType.Count} элементов)");
        }

        builder.AppendLine();
        builder.AppendLine("3. **Общие рекомендации:**");
        builder.AppendLine("   - Начните с модов, имеющих наибольшее количество непереведенных элементов");
        builder.AppendLine("   - Обратите внимание на типы контента, которые встречаются чаще всего");
        builder.AppendLine("   - Проверьте наличие проблем с кодировкой в именах элементов");
    }
}

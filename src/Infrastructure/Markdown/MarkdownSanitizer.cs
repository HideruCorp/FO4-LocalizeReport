using LocalizeReport.Domain.Contracts;

namespace LocalizeReport.Infrastructure.Markdown;

public sealed class MarkdownSanitizer : IMarkdownSanitizer
{
    public string EscapeTableCell(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        return input
            .Replace("|", "\\|", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal);
    }
}
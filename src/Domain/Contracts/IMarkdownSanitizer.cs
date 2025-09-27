namespace LocalizeReport.Domain.Contracts;

public interface IMarkdownSanitizer
{
    string EscapeTableCell(string? input);
}
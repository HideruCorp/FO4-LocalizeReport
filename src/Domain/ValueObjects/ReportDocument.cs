using System.Text;

namespace LocalizeReport.Domain.ValueObjects;

public sealed record ReportDocument(
    string Path,
    string Content,
    Encoding Encoding,
    bool OpenAfterSave);
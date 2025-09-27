using System.Text;

namespace LocalizeReport.Domain.ValueObjects;

public sealed record ReportContext(
    DateTime GeneratedAt,
    string ReportPath,
    Encoding Encoding,
    bool OpenAfterSave);
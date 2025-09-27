using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Domain.Contracts;

public interface IContentScanner
{
    ContentScanResult Scan(IFallout4Environment environment);
}

using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Domain.Contracts;

public interface IReportBuilder
{
    ReportDocument Build(ContentScanResult result, ReportContext context);
}
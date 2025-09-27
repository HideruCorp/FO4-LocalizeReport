using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Domain.Contracts;

public interface IReportPublisher
{
    void Publish(ReportDocument document);
}
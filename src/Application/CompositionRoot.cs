using LocalizeReport.Domain.Contracts;
using LocalizeReport.Infrastructure.Bethesda;
using LocalizeReport.Infrastructure.Encoding;
using LocalizeReport.Infrastructure.IO;
using LocalizeReport.Infrastructure.Markdown;
using LocalizeReport.Infrastructure.Translation;
using LocalizeReport.Reporting.Markdown;

namespace LocalizeReport.Application;

internal static class CompositionRoot
{
    internal static ApplicationServices Compose()
    {
        IEncodingInspector encodingInspector = new EncodingInspector();
        ITranslationEvaluator translationEvaluator = new TranslationEvaluator(encodingInspector);
        IEnvironmentFactory environmentFactory = new MutagenEnvironmentFactory();
        IContentScanner contentScanner = new MutagenContentScanner(translationEvaluator, encodingInspector);
        IMarkdownSanitizer markdownSanitizer = new MarkdownSanitizer();
        IReportBuilder reportBuilder = new MarkdownReportBuilder(markdownSanitizer);
        IReportPublisher reportPublisher = new FileReportPublisher();

        return new ApplicationServices(
            EnvironmentFactory: environmentFactory,
            ContentScanner: contentScanner,
            ReportBuilder: reportBuilder,
            ReportPublisher: reportPublisher);
    }
}

internal sealed record ApplicationServices(
    IEnvironmentFactory EnvironmentFactory,
    IContentScanner ContentScanner,
    IReportBuilder ReportBuilder,
    IReportPublisher ReportPublisher);
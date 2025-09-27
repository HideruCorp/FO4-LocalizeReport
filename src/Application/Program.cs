using System.Text;
using LocalizeReport.Domain.ValueObjects;
using Mutagen.Bethesda.Environments;

namespace LocalizeReport.Application;

internal static class Program
{
    private const string ReportFileName = "Report.md";

    private static void Main()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        var services = CompositionRoot.Compose();

        using IFallout4Environment environment = services.EnvironmentFactory.CreateEnvironment();

        Console.WriteLine($"Data folder is: {environment.DataFolderPath}");
        LogLoadOrder(environment);

        var scanResult = services.ContentScanner.Scan(environment);

        var context = new ReportContext(
            GeneratedAt: DateTime.Now,
            ReportPath: ReportFileName,
            Encoding: Encoding.UTF8,
            OpenAfterSave: true);

        var document = services.ReportBuilder.Build(scanResult, context);

        services.ReportPublisher.Publish(document);

        Console.WriteLine($"Отчет сохранен в файл: {document.Path}");
    }

    private static void LogLoadOrder(IGameEnvironment environment)
    {
        foreach (var modEntry in environment.LoadOrder)
        {
            Console.WriteLine($"{modEntry.Key} {modEntry.Value}");
        }
    }
}

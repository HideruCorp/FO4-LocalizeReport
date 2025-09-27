using System.Diagnostics;
using LocalizeReport.Domain.Contracts;
using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Infrastructure.IO;

public sealed class FileReportPublisher : IReportPublisher
{
    public void Publish(ReportDocument document)
    {
        EnsureDirectoryExists(document.Path);
        File.WriteAllText(document.Path, document.Content, document.Encoding);

        if (document.OpenAfterSave)
        {
            TryOpen(document.Path);
        }
    }

    private static void EnsureDirectoryExists(string path)
    {
        string directory = Path.GetDirectoryName(path) ?? string.Empty;
        if (string.IsNullOrEmpty(directory))
        {
            return;
        }

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static void TryOpen(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine($"Ошибка: Файл не найден по пути '{path}'");
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(path)
            {
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось открыть файл. Ошибка: {exception.Message}");
        }
    }
}
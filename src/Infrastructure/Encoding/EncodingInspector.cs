using System.Text;
using LocalizeReport.Domain.Contracts;
using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Infrastructure.Encoding;

public sealed class EncodingInspector : IEncodingInspector
{
    private static readonly char[] LatinExtended =
    [
        .. Enumerable.Range('\u00C0', '\u00FF' - '\u00C0' + 1)
            .Select(value => (char)value)
    ];

    public bool ContainsCyrillic(string text)
    {
        foreach (char character in text)
        {
            if ((character >= 'А' && character <= 'я') || character == 'Ё' || character == 'ё')
            {
                return true;
            }
        }

        return false;
    }

    public bool HasEncodingArtifacts(string text)
    {
        bool hasLatinExtended = text.Any(LatinExtended.Contains);
        if (hasLatinExtended && ContainsCyrillic(text))
        {
            return true;
        }

        return text.Contains('Ð', StringComparison.Ordinal) ||
               text.Contains('Ñ', StringComparison.Ordinal) ||
               text.Contains('Ø', StringComparison.Ordinal) ||
               text.Contains('Þ', StringComparison.Ordinal) ||
               text.Contains('€', StringComparison.Ordinal) ||
               text.Contains('‚', StringComparison.Ordinal) ||
               text.Contains('ƒ', StringComparison.Ordinal) ||
               text.Contains('„', StringComparison.Ordinal) ||
               text.Contains('…', StringComparison.Ordinal) ||
               text.Contains('†', StringComparison.Ordinal) ||
               text.Contains('‡', StringComparison.Ordinal) ||
               text.Contains('ˆ', StringComparison.Ordinal) ||
               text.Contains('‰', StringComparison.Ordinal) ||
               text.Contains('Š', StringComparison.Ordinal) ||
               text.Contains('‹', StringComparison.Ordinal) ||
               text.Contains('Œ', StringComparison.Ordinal) ||
               text.Contains('•', StringComparison.Ordinal) ||
               text.Contains('˜', StringComparison.Ordinal) ||
               text.Contains('™', StringComparison.Ordinal) ||
               text.Contains('š', StringComparison.Ordinal) ||
               text.Contains('›', StringComparison.Ordinal) ||
               text.Contains('œ', StringComparison.Ordinal) ||
               text.Contains('ž', StringComparison.Ordinal) ||
               text.Contains('Ÿ', StringComparison.Ordinal);
    }

    public EncodingNormalizationResult Normalize(string text, bool includeLogs)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new EncodingNormalizationResult(text, hadArtifacts: false, logs: Array.Empty<string>());
        }

        var logs = includeLogs ? new List<string>() : new List<string>(capacity: 0);
        if (includeLogs)
        {
            logs.Add($"Original input: '{text}' (length: {text.Length})");
        }

        bool hasArtifacts = HasEncodingArtifacts(text);
        if (includeLogs)
        {
            logs.Add($"Has encoding artifacts: {hasArtifacts}");
        }

        if (!hasArtifacts)
        {
            if (includeLogs)
            {
                logs.Add("No artifacts detected, returning original");
            }

            return new EncodingNormalizationResult(text, hadArtifacts: false, logs: logs);
        }

        try
        {
            if (includeLogs)
            {
                logs.Add("Trying UTF-8 byte restoration method");
            }

            byte[] originalBytes = System.Text.Encoding.GetEncoding(1252).GetBytes(text);
            if (includeLogs)
            {
                logs.Add($"Original bytes: [{string.Join(", ", originalBytes.Select(b => b.ToString("X2")))}]");
            }

            string utf8Result = System.Text.Encoding.UTF8.GetString(originalBytes);
            if (includeLogs)
            {
                logs.Add($"UTF-8 interpretation: '{utf8Result}'");
            }

            bool containsCyrillic = ContainsCyrillic(utf8Result);
            bool isValidUtf8 = !utf8Result.Contains('\uFFFD');

            if (containsCyrillic && isValidUtf8)
            {
                if (includeLogs)
                {
                    logs.Add("UTF-8 byte restoration successful");
                }

                return new EncodingNormalizationResult(utf8Result, hadArtifacts: true, logs: logs);
            }
        }
        catch (Exception exception)
        {
            if (includeLogs)
            {
                logs.Add($"Exception: {exception.Message}");
            }
        }

        if (includeLogs)
        {
            logs.Add("All methods failed, returning original");
        }

        return new EncodingNormalizationResult(text, hadArtifacts: true, logs: logs);
    }
}
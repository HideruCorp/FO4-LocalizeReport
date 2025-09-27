using LocalizeReport.Domain.ValueObjects;

namespace LocalizeReport.Domain.Contracts;

public interface IEncodingInspector
{
    bool ContainsCyrillic(string text);
    bool HasEncodingArtifacts(string text);
    EncodingNormalizationResult Normalize(string text, bool includeLogs);
}
namespace LocalizeReport.Domain.ValueObjects;

public sealed class EncodingNormalizationResult
{
    public EncodingNormalizationResult(string value, bool hadArtifacts, IReadOnlyList<string> logs)
    {
        Value = value;
        HadArtifacts = hadArtifacts;
        Logs = logs;
    }

    public string Value { get; }
    public bool HadArtifacts { get; }
    public IReadOnlyList<string> Logs { get; }
}
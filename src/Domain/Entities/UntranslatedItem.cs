namespace LocalizeReport.Domain.Entities;

public sealed class UntranslatedItem
{
    public UntranslatedItem(
        string name,
        string editorId,
        string formKey,
        string modKey,
        string contentType,
        bool hadEncodingArtifacts,
        IReadOnlyList<string> decodeLogs,
        IReadOnlyList<VariantEntry> variants)
    {
        Name = name;
        EditorId = editorId;
        FormKey = formKey;
        ModKey = modKey;
        ContentType = contentType;
        HasEncodingArtifacts = hadEncodingArtifacts;
        DecodeLogs = decodeLogs;
        Variants = variants;
    }

    public string Name { get; }
    public string EditorId { get; }
    public string FormKey { get; }
    public string ModKey { get; }
    public string ContentType { get; }
    public bool HasEncodingArtifacts { get; }
    public IReadOnlyList<string> DecodeLogs { get; }
    public IReadOnlyList<VariantEntry> Variants { get; }
}

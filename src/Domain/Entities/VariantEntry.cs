namespace LocalizeReport.Domain.Entities;

public sealed class VariantEntry
{
    public VariantEntry(string name, string modKey, string editorId)
    {
        Name = name;
        ModKey = modKey;
        EditorId = editorId;
    }

    public string Name { get; }
    public string ModKey { get; }
    public string EditorId { get; }
}
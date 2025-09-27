using LocalizeReport.Domain.Contracts;
using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Strings;

namespace LocalizeReport.Infrastructure.Translation;

public sealed class TranslationEvaluator : ITranslationEvaluator
{
    private readonly IEncodingInspector _encodingInspector;

    public TranslationEvaluator(IEncodingInspector encodingInspector)
    {
        _encodingInspector = encodingInspector;
    }

    public bool IsTranslated(ITranslatedStringGetter? name)
    {
        string value = name?.Lookup(Language.Russian) ?? name?.ToString() ?? string.Empty;
        if (string.IsNullOrEmpty(value))
        {
            return true;
        }

        if (_encodingInspector.ContainsCyrillic(value))
        {
            return true;
        }

        var normalized = _encodingInspector.Normalize(value, includeLogs: false);
        return _encodingInspector.ContainsCyrillic(normalized.Value);
    }
}

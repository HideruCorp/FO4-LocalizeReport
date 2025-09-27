using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Strings;

namespace LocalizeReport.Domain.Contracts;

public interface ITranslationEvaluator
{
    bool IsTranslated(ITranslatedStringGetter? name);
}

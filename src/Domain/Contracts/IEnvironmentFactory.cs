using Mutagen.Bethesda.Environments;
using Mutagen.Bethesda.Fallout4;

namespace LocalizeReport.Domain.Contracts;

public interface IEnvironmentFactory
{
    IFallout4Environment CreateEnvironment();
}

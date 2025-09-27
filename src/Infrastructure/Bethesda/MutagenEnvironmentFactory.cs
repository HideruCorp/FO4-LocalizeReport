using LocalizeReport.Domain.Contracts;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Environments;
using Mutagen.Bethesda.Fallout4;

namespace LocalizeReport.Infrastructure.Bethesda;

public sealed class MutagenEnvironmentFactory : IEnvironmentFactory
{
    public IFallout4Environment CreateEnvironment()
    {
        return GameEnvironment.Typical.Fallout4(Fallout4Release.Fallout4);
    }
}

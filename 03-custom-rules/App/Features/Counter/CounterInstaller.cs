using ABox.Composition.Installers;
using Ruled.App.Features.Counter.Infrastructure;

namespace Ruled.App.Features.Counter;

public sealed class CounterInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Single<CountStore>();
    }
}

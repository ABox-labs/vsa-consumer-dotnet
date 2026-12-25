using ABox.Composition.Installers;
using Tested.App.Features.Counter.Infrastructure;

namespace Tested.App.Features.Counter;

public sealed class CounterInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Single<CountStore>();
    }
}

using ABox.Composition.Installers;
using Minimal.App.Features.Counter.Infrastructure;

namespace Minimal.App.Features.Counter;

public sealed class CounterInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Single<CountStore>();
    }
}

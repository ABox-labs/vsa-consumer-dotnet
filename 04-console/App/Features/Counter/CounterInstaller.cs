using ABox.Composition.Installers;
using Terminal.App.Features.Counter.Infrastructure;

namespace Terminal.App.Features.Counter;

public sealed class CounterInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Single<CountStore>();
        context.Single<CountWriter>();
    }
}

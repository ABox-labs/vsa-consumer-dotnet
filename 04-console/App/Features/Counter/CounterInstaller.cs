using ABox.Composition.Installers;
using ABox.Vsa.Infrastructure;
using Terminal.App.Features.Counter.Domain;
using Terminal.App.Features.Counter.Infrastructure;

namespace Terminal.App.Features.Counter;

public sealed class CounterInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<IRepository<Count, string>, CountRepository>();
    }
}

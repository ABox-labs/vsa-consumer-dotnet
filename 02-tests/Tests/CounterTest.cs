using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using Tested.App.Features.Counter.Presenters;

namespace Tested.Tests;

public abstract class CounterTest
{
    private OwnedScope root = null!;
    private OwnedScope scope = null!;

    protected IServiceProvider Services => scope.Services;

    [SetUp]
    public void Compose()
    {
        root = new CompositionRoot().Detect(typeof(CounterPresenter).Assembly).Build(new MicrosoftBridge());
        scope = root.CreateChild();
    }

    [TearDown]
    public async Task DisposeScopes()
    {
        await scope.DisposeAsync();
        await root.DisposeAsync();
    }
}

using Microsoft.Extensions.DependencyInjection;
using Tested.App.Features.Counter.Presenters;

namespace Tested.Tests;

public sealed class CounterPresenterTests: CounterTest
{
    [Test]
    public async Task The_value_follows_the_request()
    {
        CounterPresenter counter = Services.GetRequiredService<CounterPresenter>();

        await counter.IncrementAsync();
        await counter.IncrementAsync();

        Assert.That(counter.Value, Is.EqualTo(2));
        Assert.That(counter.Increment.Error, Is.Null);
    }
}

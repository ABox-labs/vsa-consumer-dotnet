using Microsoft.Extensions.DependencyInjection;
using Tested.App.Features.Counter.Presenters;

namespace Tested.Tests;

public sealed class CounterPresenterTests: CounterTest
{
    [Test]
    public async Task The_value_follows_the_command()
    {
        CounterPresenter counter = Services.GetRequiredService<CounterPresenter>();

        await counter.IncrementAsync();
        int first = counter.Value;
        await counter.IncrementAsync();

        Assert.That(counter.Value, Is.EqualTo(first + 1));
        Assert.That(counter.Increment.Error, Is.Null);
    }
}

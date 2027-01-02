using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using Microsoft.Extensions.DependencyInjection;
using Tested.App.Features.Counter.Slices.Increment;

namespace Tested.Tests;

public sealed class IncrementTests: CounterTest
{
    [Test]
    public async Task Each_command_adds_one()
    {
        IBus bus = Services.GetRequiredService<IBus>();

        Result<IncrementResponse> first = await bus.Send(new IncrementCommand(nameof(Each_command_adds_one)));
        Result<IncrementResponse> second = await bus.Send(new IncrementCommand(nameof(Each_command_adds_one)));

        Assert.That(first.Value, Is.EqualTo(new IncrementResponse(1)));
        Assert.That(second.Value, Is.EqualTo(new IncrementResponse(2)));
    }

    [Test]
    public async Task Each_name_has_its_own_count()
    {
        IBus bus = Services.GetRequiredService<IBus>();

        await bus.Send(new IncrementCommand("first name"));
        Result<IncrementResponse> other = await bus.Send(new IncrementCommand("second name"));

        Assert.That(other.Value, Is.EqualTo(new IncrementResponse(1)));
    }
}

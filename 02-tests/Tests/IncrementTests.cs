using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using Microsoft.Extensions.DependencyInjection;
using Tested.App.Features.Counter.Slices.Increment;

namespace Tested.Tests;

public sealed class IncrementTests: CounterTest
{
    [Test]
    public async Task Each_request_adds_one()
    {
        IBus bus = Services.GetRequiredService<IBus>();

        Result<IncrementResponse> first = await bus.Send(new IncrementRequest());
        Result<IncrementResponse> second = await bus.Send(new IncrementRequest());

        Assert.That(first.Value, Is.EqualTo(new IncrementResponse(1)));
        Assert.That(second.Value, Is.EqualTo(new IncrementResponse(2)));
    }
}

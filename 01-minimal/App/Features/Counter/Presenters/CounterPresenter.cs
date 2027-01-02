using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using ABox.Vsa.Presenters;
using Minimal.App.Features.Counter.Slices.Increment;

namespace Minimal.App.Features.Counter.Presenters;

public sealed class CounterPresenter(IBus bus): Presenter(bus)
{
    private const string Name = "clicks";

    public int Value { get; private set; }

    public OpState Increment { get; } = new();

    public Task IncrementAsync()
    {
        return Run(Increment, async () =>
        {
            Result<IncrementResponse> result = await Bus.Send(new IncrementCommand(Name));
            if(result.IsSuccess)
            {
                Value = result.Value.Value;
            }
            return result.Error;
        });
    }
}

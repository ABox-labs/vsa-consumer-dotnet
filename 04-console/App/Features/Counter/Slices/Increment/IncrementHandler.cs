using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using Microsoft.Extensions.Logging;
using Terminal.App.Features.Counter.Infrastructure;
using Terminal.App.Plugins.Journal.Handlers;

namespace Terminal.App.Features.Counter.Slices.Increment;

public sealed class IncrementHandler(CountStore store, CountWriter writer, ILogger<IncrementHandler> logger)
    : JournaledHandler<IncrementCommand, IncrementResponse>(logger)
{
    protected override Task<Result<IncrementResponse>> HandleJournaledAsync(IEnvelope<IncrementCommand> envelope)
    {
        for(int i = 0; i < envelope.Message.Times; i++)
        {
            writer.Write(store.Increment());
        }
        return Task.FromResult<Result<IncrementResponse>>(new IncrementResponse(store.Value));
    }
}

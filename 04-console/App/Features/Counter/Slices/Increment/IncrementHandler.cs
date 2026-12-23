namespace Terminal.Features.Counter.Slices.Increment;

using ABox.Messages.Contracts;
using Microsoft.Extensions.Logging;
using Terminal.Features.Counter.Infrastructure;
using Terminal.Plugins.Journal.Handlers;

sealed class IncrementHandler(CountStore store, CountWriter writer, ILogger<IncrementHandler> journal)
    : JournaledHandler<IncrementCommand, IncrementResponse>(journal) {
    protected override Task<Result<IncrementResponse>> HandleJournaledAsync(IEnvelope<IncrementCommand> envelope) {
        for (var i = 0; i < envelope.Message.Times; i++) {
            writer.Write(store.Increment());
        }
        return Task.FromResult<Result<IncrementResponse>>(new IncrementResponse(store.Value));
    }
}

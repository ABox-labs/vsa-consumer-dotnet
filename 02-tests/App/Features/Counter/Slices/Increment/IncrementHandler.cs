using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Vsa.Infrastructure;
using Microsoft.Extensions.Logging;
using Tested.App.Features.Counter.Domain;
using Tested.App.Plugins.Journal.Handlers;

namespace Tested.App.Features.Counter.Slices.Increment;

public sealed class IncrementHandler(IRepository<Count, string> counts, ILogger<IncrementHandler> logger)
    : JournaledHandler<IncrementCommand, IncrementResponse>(logger)
{
    protected override async Task<Result<IncrementResponse>> HandleJournaledAsync(IEnvelope<IncrementCommand> envelope)
    {
        string name = envelope.Message.Name;
        Count count = await counts.GetAsync(name, envelope.Cancellation) ?? new Count(name);
        count.Add(1);
        counts.Add(count);
        await counts.SaveChangesAsync(envelope.Cancellation);
        return new IncrementResponse(count.Value);
    }
}

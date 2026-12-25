using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using Microsoft.Extensions.Logging;
using Tested.App.Features.Counter.Infrastructure;
using Tested.App.Plugins.Journal.Handlers;

namespace Tested.App.Features.Counter.Slices.Increment;

public sealed class IncrementHandler(CountStore store, ILogger<IncrementHandler> logger)
    : JournaledHandler<IncrementRequest, IncrementResponse>(logger)
{
    protected override Task<Result<IncrementResponse>> HandleJournaledAsync(IEnvelope<IncrementRequest> envelope)
    {
        return Task.FromResult<Result<IncrementResponse>>(new IncrementResponse(store.Increment()));
    }
}

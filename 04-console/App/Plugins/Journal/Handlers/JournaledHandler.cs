using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Microsoft.Extensions.Logging;

namespace Terminal.App.Plugins.Journal.Handlers;

public abstract class JournaledHandler<TMessage, TResponse>(ILogger logger): Handler<TMessage, TResponse>
    where TMessage : Message<TResponse>
{
    public sealed override async Task<Result<TResponse>> HandleAsync(IEnvelope<TMessage> envelope)
    {
        Result<TResponse> result = await HandleJournaledAsync(envelope);
        logger.LogInformation("Journal: {Message} gave {Outcome}", typeof(TMessage).Name, result.IsSuccess ? result.Value : result.Error);
        return result;
    }

    protected abstract Task<Result<TResponse>> HandleJournaledAsync(IEnvelope<TMessage> envelope);
}

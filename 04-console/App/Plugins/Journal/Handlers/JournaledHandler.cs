namespace Terminal.Plugins.Journal.Handlers;

using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Microsoft.Extensions.Logging;

public abstract class JournaledHandler<TCommand, TResponse>(ILogger journal) : Handler<TCommand, TResponse>
    where TCommand : class, ICommand<TResponse>
    where TResponse : IResponse {
    public sealed override async Task<Result<TResponse>> HandleAsync(IEnvelope<TCommand> envelope) {
        var result = await HandleJournaledAsync(envelope);
        journal.LogInformation("Journal: {Command} gave {Outcome}", typeof(TCommand).Name,
            result.IsSuccess ? result.Value : result.Error);
        return result;
    }

    protected abstract Task<Result<TResponse>> HandleJournaledAsync(IEnvelope<TCommand> envelope);
}

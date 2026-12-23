namespace Terminal.Features.Counter.Slices.Increment;

using ABox.Messages.Contracts;

public sealed record IncrementCommand(int Times = 3) : ICommand<IncrementResponse>;

namespace Terminal.Features.Counter.Slices.Increment;

using ABox.Messages.Contracts;

public sealed record IncrementResponse(int Value) : IResponse;

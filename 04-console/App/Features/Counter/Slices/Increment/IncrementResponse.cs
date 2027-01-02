using ABox.Vsa.Messages;

namespace Terminal.App.Features.Counter.Slices.Increment;

public sealed record IncrementResponse(int Value): IResponse;

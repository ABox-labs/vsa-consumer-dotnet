using ABox.Vsa.Messages;

namespace Ruled.App.Features.Counter.Slices.Increment;

public sealed record IncrementResponse(int Value): IResponse;

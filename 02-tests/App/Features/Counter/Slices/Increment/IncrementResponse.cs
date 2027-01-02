using ABox.Vsa.Messages;

namespace Tested.App.Features.Counter.Slices.Increment;

public sealed record IncrementResponse(int Value): IResponse;

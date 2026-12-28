using ABox.Vsa.Messages;

namespace Tested.App.Features.Counter.Slices.Increment;

public sealed record IncrementRequest(string Name): Request<IncrementResponse>;

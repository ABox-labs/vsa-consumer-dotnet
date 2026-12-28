using ABox.Vsa.Messages;

namespace Minimal.App.Features.Counter.Slices.Increment;

public sealed record IncrementRequest(string Name): Request<IncrementResponse>;

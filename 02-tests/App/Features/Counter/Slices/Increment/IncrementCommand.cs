using System.ComponentModel;
using ABox.Messages.Messages;

namespace Tested.App.Features.Counter.Slices.Increment;

[Description("Adds 1 to a counter.")]
public sealed record IncrementCommand(string Name): Command<IncrementResponse>
{
    public override string Key => "counter/increment";
}

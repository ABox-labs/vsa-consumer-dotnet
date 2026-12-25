using System.ComponentModel;
using ABox.Messages.Messages;

namespace Terminal.App.Features.Counter.Slices.Increment;

[Description("Adds to the counter.")]
public sealed record IncrementCommand(int Times = 3): Command<IncrementResponse>
{
    public override string Key => "counter/increment";
}

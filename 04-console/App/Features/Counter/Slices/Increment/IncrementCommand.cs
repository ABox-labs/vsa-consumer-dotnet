using System.ComponentModel;
using ABox.Messages.Messages;

namespace Terminal.App.Features.Counter.Slices.Increment;

[Description("Adds to a counter.")]
public sealed record IncrementCommand(string Name, int Times = 1): Command<IncrementResponse>
{
    public override string Key => "counter/increment";
}

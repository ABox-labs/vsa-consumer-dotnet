using ABox.Vsa.Domain;

namespace Terminal.App.Features.Counter.Domain;

public sealed class Count: Entity<string>
{
    public Count(string id, int value = 0)
    {
        Id = id;
        Value = value;
    }

    public int Value { get; private set; }

    public void Add(int times)
    {
        Value += times;
    }
}

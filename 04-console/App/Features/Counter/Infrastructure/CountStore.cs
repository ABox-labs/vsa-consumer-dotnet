namespace Terminal.App.Features.Counter.Infrastructure;

public sealed class CountStore
{
    private int value;

    public int Value => Volatile.Read(ref value);

    public int Increment()
    {
        return Interlocked.Increment(ref value);
    }
}

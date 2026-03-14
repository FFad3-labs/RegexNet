namespace RegexNet.Core.NFA;

public class StateFactory
{
    private int _counter = 0;
    public State Next() => new(_counter++);
}
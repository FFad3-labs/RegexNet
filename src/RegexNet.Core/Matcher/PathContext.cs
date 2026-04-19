using RegexNet.Core.NFA;

namespace RegexNet.Core.Matcher;

public class PathContext
{
    public PathContextKey Key => new(End, CurrentState, _fingerPrint);
    private int _fingerPrint;

    public PathContext(int start, State currentState)
    {
        Start = End = start;
        CurrentState = currentState;
    }

    private PathContext(int start, int end, int fingerPrint, State currentState, CaptureCollection captures)
    {
        Start = start;
        End = end;
        _fingerPrint = fingerPrint;
        CurrentState = currentState;
        Captures = captures;
    }

    public int Start { get; }
    public int End { get; private set; }
    public State CurrentState { get; private set; }
    public CaptureCollection Captures { get; } = new();

    public void EnterGroup(int id)
    {
        Captures.Open(id, End);
        _fingerPrint = Mix(_fingerPrint, Captures.FingerPrint);
    }

    public void ExitGroup(int id)
    {
        Captures.Close(id, End);
        _fingerPrint = Mix(_fingerPrint, Captures.FingerPrint);
    }

    public void TransitionTo(State state)
    {
        CurrentState = state;
        _fingerPrint = Mix(_fingerPrint, state.Id);
    }

    public void Consume(char c)
    {
        End++;
        _fingerPrint = Mix(_fingerPrint, c);
    }

    public PathContext Clone()
    {
        return new PathContext(Start, End, _fingerPrint, CurrentState, Captures.Clone());
    }

    private static int Mix(int current, int value)
    {
        unchecked
        {
            return (current * 31) ^ value;
        }
    }
}
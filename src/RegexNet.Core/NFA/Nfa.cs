using RegexNet.Core.Parsing;

namespace RegexNet.Core.NFA;

public class Nfa(
    State start,
    State end,
    IReadOnlySet<State> states,
    IReadOnlySet<Transition> transitions,
    Dictionary<State, IReadOnlyList<Transition>> outgoing,
    Dictionary<State, IReadOnlyList<Transition>> incoming)
{
    public State Start { get; } = start;
    public State End { get; } = end;
    public IReadOnlySet<State> States { get; } = states;
    public IReadOnlySet<Transition> Transitions { get; } = transitions;
    private readonly Dictionary<State, IReadOnlyList<Transition>> _outgoing = outgoing;
    private readonly Dictionary<State, IReadOnlyList<Transition>> _incoming = incoming;

    public IEnumerable<Transition> GetOutgoingTransitions(State state) => _outgoing[state];
    public IEnumerable<Transition> GetIncomingTransitions(State state) => _incoming[state];

    public static Nfa Build(Node node)
    {
        var stateFactory = new StateFactory();
        var transitionFactory = new TransitionFactory();
        var builder = new ThompsonNfaBuilder(stateFactory, transitionFactory);
        return builder.Build(node);
    }
}
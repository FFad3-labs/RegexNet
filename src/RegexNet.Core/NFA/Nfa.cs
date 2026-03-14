using RegexNet.Core.Parsing;

namespace RegexNet.Core.NFA;

public class Nfa(
    State start,
    State end,
    IReadOnlyCollection<State> states,
    IReadOnlyCollection<Transition> transitions,
    IReadOnlyDictionary<State, IReadOnlyList<Transition>> outgoing,
    IReadOnlyDictionary<State, IReadOnlyList<Transition>> incoming)
{
    public State Start { get; } = start;
    public State End { get; } = end;
    public IReadOnlyCollection<State> States { get; } = states;
    public IReadOnlyCollection<Transition> Transitions { get; } = transitions;
    public IReadOnlyDictionary<State, IReadOnlyList<Transition>> Outgoing { get; } = outgoing;
    public IReadOnlyDictionary<State, IReadOnlyList<Transition>> Incoming { get; } = incoming;

    public static Nfa Build(Node node)
    {
        var stateFactory = new StateFactory();
        var transitionFactory = new TransitionFactory();
        var builder = new NfaBuilder(stateFactory, transitionFactory);
        return builder.Build(node);
    }
}

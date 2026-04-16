using RegexNet.Core.Parsing;

namespace RegexNet.Core.NFA;

public class ThompsonNfaBuilder
{
    private sealed record NfaFragment(State Start, State End);

    private sealed class NfaBuilderContext
    {
        private readonly StateFactory _stateFactory;
        private readonly TransitionFactory _transitionFactory;

        private readonly HashSet<State> _states = new();
        private readonly HashSet<Transition> _transitions = new();
        private readonly Dictionary<State, List<Transition>> _outgoing = new();
        private readonly Dictionary<State, List<Transition>> _incoming = new();

        public NfaBuilderContext(StateFactory stateFactory, TransitionFactory transitionFactory)
        {
            _stateFactory = stateFactory;
            _transitionFactory = transitionFactory;
        }

        public State NewState()
        {
            var state = _stateFactory.Next();
            _states.Add(state);
            _outgoing[state] = [];
            _incoming[state] = [];
            return state;
        }

        public Nfa ToNfa(State start, State end)
        {
            _states.Add(start);
            _states.Add(end);

            return new Nfa(
                start,
                end,
                _states,
                _transitions,
                _outgoing.ToDictionary(kvp => kvp.Key, kvp => (IReadOnlyList<Transition>)kvp.Value.AsReadOnly()),
                _incoming.ToDictionary(kvp => kvp.Key, kvp => (IReadOnlyList<Transition>)kvp.Value.AsReadOnly())
            );
        }

        public void Epsilon(State from, State to)
            => AddTransition(_transitionFactory.Epsilon(from, to));

        public void Any(State from, State to)
            => AddTransition(_transitionFactory.Any(from, to));

        public void Character(State from, State to, char value)
            => AddTransition(_transitionFactory.Character(from, to, value));

        private void AddTransition(Transition transition)
        {
            if (!_states.Contains(transition.From))
                throw new InvalidOperationException("State from doesnt exists");

            if (!_states.Contains(transition.To))
                throw new InvalidOperationException("State To doesnt exists");

            _transitions.Add(transition);

            if (!_outgoing.TryGetValue(transition.From, out var outT))
                outT = _outgoing[transition.From] = [];

            outT.Add(transition);

            if (!_incoming.TryGetValue(transition.To, out var inT))
                inT = _incoming[transition.To] = [];

            inT.Add(transition);
        }
    }

    private readonly StateFactory _stateFactory;
    private readonly TransitionFactory _transitionFactory;

    public ThompsonNfaBuilder(StateFactory stateFactory, TransitionFactory transitionFactory)
    {
        _stateFactory = stateFactory;
        _transitionFactory = transitionFactory;
    }


    public Nfa Build(Node node)
    {
        var ctx = new NfaBuilderContext(_stateFactory, _transitionFactory);
        var result = BuildFragment(node, ctx);
        return ctx.ToNfa(result.Start, result.End);
    }


    private NfaFragment BuildFragment(Node node, NfaBuilderContext ctx)
    {
        return node switch
        {
            Empty => BuildEmpty(),
            LiteralNode literalNode => BuildLiteral(literalNode),
            AlterationNode alterationNode => BuildAlteration(alterationNode),
            ConcatenationNode concatenationNode => BuildConcatenation(concatenationNode),
            DotNode => BuildAnySymbol(),
            PlusNode plusNode => BuildMinimumOne(plusNode),
            QuestionMarkNode questionMarkNode => BuildZeroOrOne(questionMarkNode),
            StarNode starNode => BuildZeroOrMore(starNode),
            GroupNode groupNode => BuildGroup(groupNode),
            _ => throw new ArgumentOutOfRangeException(nameof(node))
        };

        NfaFragment BuildEmpty()
        {
            var start = ctx.NewState();
            var end = ctx.NewState();
            ctx.Epsilon(start, end);
            return new NfaFragment(start, end);
        }


        NfaFragment BuildConcatenation(ConcatenationNode concatenationNode)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(concatenationNode.Children.Count, 0);

            var fragments = concatenationNode.Children.Select(n => BuildFragment(n, ctx)).ToArray();

            for (int i = 1; i < fragments.Length; i++)
            {
                ctx.Epsilon(fragments[i - 1].End, fragments[i].Start);
            }

            return new NfaFragment(fragments[0].Start, fragments[^1].End);
        }

        NfaFragment BuildAlteration(AlterationNode alterationNode)
        {
            var start = ctx.NewState();
            var fragments = alterationNode.Children.Select(n => BuildFragment(n, ctx)).ToArray();
            var end = ctx.NewState();

            foreach (var fragment in fragments)
            {
                ctx.Epsilon(start, fragment.Start);
                ctx.Epsilon(fragment.End, end);
            }

            return new NfaFragment(start, end);
        }

        NfaFragment BuildZeroOrMore(StarNode starNode)
        {
            var start = ctx.NewState();
            var inner = BuildFragment(starNode.Inner, ctx);
            var end = ctx.NewState();

            ctx.Epsilon(start, inner.Start);
            ctx.Epsilon(inner.End, inner.Start);
            ctx.Epsilon(inner.End, end);
            ctx.Epsilon(start, end);

            return new NfaFragment(start, end);
        }

        NfaFragment BuildMinimumOne(PlusNode plusNode)
        {
            var start = ctx.NewState();
            var inner = BuildFragment(plusNode.Inner, ctx);
            var end = ctx.NewState();

            ctx.Epsilon(start, inner.Start);
            ctx.Epsilon(inner.End, inner.Start);
            ctx.Epsilon(inner.End, end);

            return new NfaFragment(start, end);
        }

        NfaFragment BuildZeroOrOne(QuestionMarkNode questionMarkNode)
        {
            var start = ctx.NewState();
            var inner = BuildFragment(questionMarkNode.Inner, ctx);
            var end = ctx.NewState();

            ctx.Epsilon(start, inner.Start);
            ctx.Epsilon(inner.End, end);
            ctx.Epsilon(start, end);

            return new NfaFragment(start, end);
        }

        NfaFragment BuildAnySymbol()
        {
            var start = ctx.NewState();
            var end = ctx.NewState();
            ctx.Any(start, end);
            return new NfaFragment(start, end);
        }

        NfaFragment BuildLiteral(LiteralNode literalNode)
        {
            var start = ctx.NewState();
            var end = ctx.NewState();
            ctx.Character(start, end, literalNode.Value);
            return new NfaFragment(start, end);
        }
        
        NfaFragment BuildGroup(GroupNode groupNode)
        {
            //TODO: This is to add Capture
            // var start = ctx.NewState();
            // var inner = Build(groupNode.Inner, ctx);
            // var end = ctx.NewState();
            //
            // ctx.Epsilon(start, inner.Start);
            // ctx.Epsilon(inner.End, end);
            // return new NfaFragment(start, end);
            return BuildFragment(groupNode.Inner, ctx);
            
        }
    }
}
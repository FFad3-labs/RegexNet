using RegexNet.Core.NFA;

namespace RegexNet.Core.Matcher;

public class NfaMatcher
{
    public static List<MatchResult> FindAllMatches(Nfa nfa, string input,
        MatchOptions? options = null)
    {
        options ??= MatchOptions.Default;
        var nextPositionSelector = GetNextPositionSelector(options.OverlapStrategy);
        var results = new List<MatchResult>();
        var pos = 0;
        while (pos <= input.Length)
        {
            var match = FindFirstMatch(nfa, input, pos, options);

            if (!match.Success)
            {
                pos += 1;
                continue;
            }

            results.Add(match);
            pos = nextPositionSelector(match);
        }

        return results;
    }

    private static Func<MatchResult, int> GetNextPositionSelector(OverlapStrategy strategy)
        => strategy switch
        {
            OverlapStrategy.Disallow => GetNextPositionWithoutOverlap,
            OverlapStrategy.Allow => GetNextPositionWithOverlap,
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, null)
        };

    private static int GetNextPositionWithoutOverlap(MatchResult m)
    {
        return m.Start + (m.Length == 0 ? 1 : m.Length);
    }

    private static int GetNextPositionWithOverlap(MatchResult m)
    {
        return m.Start + 1;
    }


    public static MatchResult FindFirstMatch(Nfa nfa, string input, int startAt = 0,
        MatchOptions? options = null)
    {
        options ??= MatchOptions.Default;
        var selectEnd = GetCandidateSelector(options.SelectionStrategy);

        for (int i = startAt; i <= input.Length; i++)
        {
            var result = MatchFromPosition(i, input, nfa, selectEnd);
            if (result.Success)
                return result;
        }

        return MatchResult.NoMatch;
    }

    private static Func<IReadOnlyList<MatchCandidate>, MatchCandidate> GetCandidateSelector(
        SelectionStrategy strategy)
        => strategy switch
        {
            SelectionStrategy.Lazy => SelectShortestCandidate,
            SelectionStrategy.Greedy => SelectLongestCandidate,
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, null)
        };

    private static MatchCandidate SelectLongestCandidate(IReadOnlyList<MatchCandidate> e)
    {
        return e[^1];
    }

    private static MatchCandidate SelectShortestCandidate(IReadOnlyList<MatchCandidate> e)
    {
        return e[0];
    }


    private static MatchResult MatchFromPosition(int startAt, string input, Nfa nfa,
        Func<IReadOnlyList<MatchCandidate>, MatchCandidate> candidateSelector)
    {
        var ctx = new PathContext(startAt, nfa.Start);
        var candidates = FindCandidatesFrom(ctx, input, nfa).ToList();

        if (candidates.Count == 0)
            return MatchResult.NoMatch;

        var bestCandidate = candidateSelector(candidates);
        return MatchResult.From(bestCandidate, input);
    }

    private static IEnumerable<MatchCandidate> FindCandidatesFrom(PathContext startContext, string input, Nfa nfa)
    {
        IReadOnlyList<PathContext> contexts = [startContext];
        while (contexts.Count > 0)
        {
            contexts = ExpandEpsilonClosure(contexts, nfa);

            foreach (var matchCandidate in GetMatches(contexts, nfa))
                yield return matchCandidate;

            contexts = MoveAll(contexts, input, nfa);
        }
    }

    private static IReadOnlyList<PathContext> MoveAll(IEnumerable<PathContext> contexts, string input, Nfa nfa)
    {
        var visited = new HashSet<PathContextKey>();
        var result = new List<PathContext>();
        foreach (var ctx in contexts)
        {
            if ((uint)ctx.End >= (uint)input.Length)
                continue;

            var symbol = input[ctx.End];

            result.AddRange(Move(symbol, ctx, nfa).Where(nextCtx => visited.Add(nextCtx.Key)));
        }

        return result;
    }


    private static IEnumerable<PathContext> Move(char symbol, PathContext ctx, Nfa nfa)
    {
        var transitions = nfa.GetOutgoingTransitions(ctx.CurrentState);

        foreach (var transition in transitions)
        {
            if (!CanConsume(transition))
                continue;

            var next = FollowTransition(ctx, transition, symbol);

            if (next is not null)
                yield return next;
        }
    }

    private static bool CanConsume(Transition transition)
        => transition switch
        {
            AnyCharacterTransition => true,
            CharacterTransition => true,
            EpsilonTransition => false,
            _ => throw new ArgumentOutOfRangeException(nameof(transition))
        };

    private static IReadOnlyList<PathContext> ExpandEpsilonClosure(IEnumerable<PathContext> contexts,
        Nfa nfa)
    {
        var q = new Queue<PathContext>(contexts);
        var visited = new HashSet<PathContextKey>();
        var closure = new List<PathContext>();

        while (q.Count > 0)
        {
            var ctx = q.Dequeue();

            if (!visited.Add(ctx.Key)) continue;

            closure.Add(ctx);

            foreach (var next in ExpandEpsilonTransitions(ctx, nfa))
                q.Enqueue(next);
        }

        return closure;
    }

    private static IEnumerable<PathContext> ExpandEpsilonTransitions(PathContext ctx, Nfa nfa)
    {
        foreach (var transition in GetEpsilonTransitions(nfa, ctx))
        {
            var next = FollowTransition(ctx, transition);

            if (next is not null)
                yield return next;
        }
    }

    private static PathContext? FollowTransition(PathContext ctx, Transition transition,
        char? symbol = null)
    {
        var clone = ctx.Clone();
        switch (transition)
        {
            case CharacterTransition characterTransition:
                if (symbol is null) return null;
                if (characterTransition.Symbol != symbol) return null;
                clone.Consume(symbol.Value);
                break;
            case EnterGroupTransition enterGroupTransition:
                clone.EnterGroup(enterGroupTransition.Id);
                break;
            case ExitGroupTransition exitGroupTransition:
                clone.ExitGroup(exitGroupTransition.Id);
                break;
            case AnyCharacterTransition:
                if (symbol is null) return null;
                clone.Consume(symbol.Value);
                break;
            case EpsilonTransition:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(transition));
        }

        clone.TransitionTo(transition.To);
        return clone;
    }

    private static IEnumerable<EpsilonTransition> GetEpsilonTransitions(Nfa nfa, PathContext ctx)
        => nfa.GetOutgoingTransitions(ctx.CurrentState)
            .OfType<EpsilonTransition>();

    private static IEnumerable<MatchCandidate> GetMatches(IEnumerable<PathContext> contexts, Nfa nfa)
        => contexts.Where(ctx => nfa.IsAcceptingState(ctx.CurrentState))
            .Select(ctx =>
                new MatchCandidate(
                    ctx.Start,
                    ctx.End,
                    ctx.Captures.Clone()
                )
            );
}
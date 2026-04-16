using RegexNet.Core.NFA;

namespace RegexNet.Core.Matcher;

public sealed class MatchOptions
{
    public static MatchOptions Default { get; } = new();

    public SelectionStrategy SelectionStrategy { get; init; } = SelectionStrategy.Greedy;
    public OverlapStrategy OverlapStrategy { get; init; } = OverlapStrategy.Disallow;
}

public class NfaMatcher
{
    public static List<MatchResult> FindAllMatches(Nfa nfa, string input,
        MatchOptions? options = null)
    {
        options ??= MatchOptions.Default;
        var getNextSearchPosition  = GetNextSearchPositionAlgorithm(options.OverlapStrategy);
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
            pos = getNextSearchPosition (match);
        }

        return results;
    }

    private static Func<MatchResult, int> GetNextSearchPositionAlgorithm(OverlapStrategy strategy)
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
        var selectEnd = GetSelectionAlgorithm(options.SelectionStrategy);

        for (int i = startAt; i <= input.Length; i++)
        {
            var result = MatchFromPosition(i, input, nfa, selectEnd);
            if (result.Success)
                return result;
        }

        return MatchResult.NoMatch;
    }

    private static Func<IReadOnlyList<int>, int> GetSelectionAlgorithm(SelectionStrategy strategy)
        => strategy switch
        {
            SelectionStrategy.Lazy => SelectShortestMatchEnd,
            SelectionStrategy.Greedy => SelectLongestMatchEnd,
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, null)
        };

    private static int SelectLongestMatchEnd(IReadOnlyList<int> e)
    {
        return e[^1];
    }

    private static int SelectShortestMatchEnd(IReadOnlyList<int> e)
    {
        return e[0];
    }


    private static MatchResult MatchFromPosition(int startAt, string input, Nfa nfa,
        Func<IReadOnlyList<int>, int> selectEnd)
    {
        var endPositions = GetMatchEndPositions(startAt, input, nfa).ToList();

        if (endPositions.Count == 0)
            return MatchResult.NoMatch;

        var bestEnd = selectEnd(endPositions);
        return MatchResult.Match(startAt, bestEnd - startAt, input);
    }

    private static IEnumerable<int> GetMatchEndPositions(int startAt, string input, Nfa nfa)
    {
        var states = GetEpsilonClosure([nfa.Start], nfa);

        if (IsMatch(states, nfa))
            yield return startAt;

        for (int i = startAt; i < input.Length; i++)
        {
            var symbol = input[i];
            states = Move(symbol, states, nfa);

            if (states.Count == 0)
                break;

            states = GetEpsilonClosure(states, nfa);

            if (IsMatch(states, nfa))
                yield return i + 1;
        }
    }


    private static HashSet<State> Move(char symbol, IEnumerable<State> states, Nfa nfa)
    {
        var nextStates = new HashSet<State>();

        foreach (var state in states)
        {
            foreach (var transition in nfa.GetOutgoingTransitions(state))
            {
                if (!CanConsume(symbol, transition))
                    continue;

                nextStates.Add(transition.To);
            }
        }

        return nextStates;
    }

    private static bool CanConsume(char symbol, Transition transition)
        => transition switch
        {
            AnyCharacterTransition => true,
            CharacterTransition characterTransition => characterTransition.Symbol == symbol,
            EpsilonTransition => false,
            _ => throw new ArgumentOutOfRangeException(nameof(transition))
        };

    private static HashSet<State> GetEpsilonClosure(IEnumerable<State> initialStates, Nfa nfa)
    {
        var q = new Queue<State>(initialStates);
        var states = new HashSet<State>();

        while (q.Count > 0)
        {
            var current = q.Dequeue();

            if (!states.Add(current)) continue;

            var epsilonTransitions = nfa.GetOutgoingTransitions(current).OfType<EpsilonTransition>();
            foreach (var transition in epsilonTransitions)
            {
                q.Enqueue(transition.To);
            }
        }

        return states;
    }

    private static bool IsMatch(IReadOnlySet<State> states, Nfa nfa)
        => states.Contains(nfa.End);
}
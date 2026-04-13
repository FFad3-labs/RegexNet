using RegexNet.Core.NFA;

namespace RegexNet.Core.Matcher;

public class NfaMatcher
{
    public static List<MatchResult> Matches(Nfa nfa, string input)
    {
        var results = new List<MatchResult>();
        var pos = 0;
        while (pos <= input.Length)
        {
            var match = Match(nfa, input, pos);

            if (!match.Success)
            {
                pos += 1;
                continue;
            }

            results.Add(match);
            pos = match.Start + (match.Length == 0 ? 1 : match.Length);
        }

        return results;
    }

    public static MatchResult Match(Nfa nfa, string input, int startAt = 0)
    {
        for (int i = startAt; i <= input.Length; i++)
        {
            var result = MatchAt(i, input, nfa);
            if (result.Success)
                return result;
        }

        return MatchResult.NoMatch;
    }

    private static MatchResult MatchAt(int startAt, string input, Nfa nfa)
    {
        var bestEnd = -1;
        var states = GetEpsilonClosure([nfa.Start], nfa);

        if (IsMatch(states, nfa))
            bestEnd = startAt;

        for (int i = startAt; i < input.Length; i++)
        {
            var symbol = input[i];
            states = Move(symbol, states, nfa);

            if (states.Count == 0)
                break;

            states = GetEpsilonClosure(states, nfa);

            if (IsMatch(states, nfa))
                bestEnd = i + 1;

            if (states.Count == 0)
                break;
        }

        if (bestEnd == -1)
            return MatchResult.NoMatch;

        var length = bestEnd - startAt;
        return MatchResult.Match(startAt, length, input);
    }

    private static HashSet<State> Move(char symbol, IEnumerable<State> states, Nfa nfa)
        => states
            .SelectMany(s => nfa.Outgoing[s])
            .Where(t => CanConsume(symbol, t))
            .Select(t => t.To)
            .ToHashSet();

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

            foreach (var target in GetEpsilonTargets(current, nfa))
            {
                q.Enqueue(target);
            }
        }

        return states;
    }

    private static IEnumerable<State> GetEpsilonTargets(State state, Nfa nfa)
        => nfa.Outgoing[state].OfType<EpsilonTransition>().Select(t => t.To);

    private static bool IsMatch(IReadOnlySet<State> states, Nfa nfa)
        => states.Contains(nfa.End);
}
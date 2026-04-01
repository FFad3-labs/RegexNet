using RegexNet.Core.NFA;

namespace RegexNet.Core.Matcher;

public class NfaMatcher
{
    public void Match(Nfa nfa, string text)
    {
        var initialStates = GetClosure([nfa.Start], nfa);
        for (int i = 0; i <= text.Length; i++)
        {
            var states = new HashSet<State>(initialStates);

            if (states.Contains(nfa.End))
                Console.WriteLine($"Match: {i}-{i}");

            for (int j = i; j < text.Length; j++)
            {
                var nextStates = new HashSet<State>();

                foreach (var state in states)
                {
                    foreach (var transition in nfa.Outgoing[state])
                    {
                        switch (transition)
                        {
                            case AnyCharacterTransition anyCharacterTransition:
                                nextStates.Add(anyCharacterTransition.To);
                                break;
                            case CharacterTransition characterTransition:
                                if (characterTransition.Symbol == text[j])
                                    nextStates.Add(characterTransition.To);
                                break;
                            case EpsilonTransition epsilonTransition:
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(nameof(transition));
                        }
                    }
                }

                states = GetClosure(nextStates, nfa);

                if (states.Contains(nfa.End))
                    Console.WriteLine($"Match: {i}-{j + 1} {text[i..(j + 1)]}");

                if (states.Count == 0)
                    break;
            }
        }
    }

    public HashSet<State> GetClosure(IEnumerable<State> state, Nfa nfa)
    {
        var q = new Queue<State>(state);
        var states = new HashSet<State>();

        while (q.Count > 0)
        {
            var current = q.Dequeue();

            if (!states.Add(current)) continue;

            var transitions = nfa.Outgoing[current];

            foreach (var transition in transitions)
            {
                if (transition is EpsilonTransition ep)
                    q.Enqueue(ep.To);
            }
        }

        return states;
    }
}
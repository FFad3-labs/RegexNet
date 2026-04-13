using RegexNet.Core.Matcher;
using RegexNet.Core.NFA;

namespace RegexNet.Core;

public class CompiledRegex
{
    public string Pattern { get; }
    private readonly Nfa _nfa;

    internal CompiledRegex(string pattern, Nfa nfa)
    {
        _nfa = nfa;
        Pattern = pattern;
    }

    public bool IsMatch(string input)
        => Match(input).Success;

    public MatchResult Match(string input)
        => NfaMatcher.Match(_nfa, input);

    public IReadOnlyList<MatchResult> Matches(string input)
        => NfaMatcher.Matches(_nfa, input);
}
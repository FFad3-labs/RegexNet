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
        => NfaMatcher.FindFirstMatch(_nfa, input);

    public IReadOnlyList<MatchResult> Matches(string input)
        => NfaMatcher.FindAllMatches(_nfa, input);
    
    public MatchResult Match(string input, MatchOptions? options)
        => NfaMatcher.FindFirstMatch(_nfa, input, 0, options);

    public IReadOnlyList<MatchResult> Matches(string input, MatchOptions? options)
        => NfaMatcher.FindAllMatches(_nfa, input, options);
}
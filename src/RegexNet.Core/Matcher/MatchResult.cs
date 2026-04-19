using System.Collections.ObjectModel;

namespace RegexNet.Core.Matcher;

public sealed record MatchResult
{
    private readonly string _input;
    public bool Success { get; }
    public int Start { get; }
    public int End { get; }
    public int Length => End - Start;

    public IReadOnlyDictionary<int, IReadOnlyList<Capture>> Captures { get; }
    public string Value => Success ? _input.Substring(Start, Length) : string.Empty;

    private static readonly IReadOnlyDictionary<int, IReadOnlyList<Capture>> EmptyCaptures =
        new ReadOnlyDictionary<int, IReadOnlyList<Capture>>(
            new Dictionary<int, IReadOnlyList<Capture>>()
        );

    public static readonly MatchResult NoMatch = new(false, -1, -1, "", EmptyCaptures);


    public static MatchResult From(MatchCandidate candidate, string input)
        => new MatchResult
        (
            true,
            candidate.Start,
            candidate.End,
            input,
            candidate.Captures.ToSnapshot()
        );

    private MatchResult(bool success, int start, int end, string input,
        IReadOnlyDictionary<int, IReadOnlyList<Capture>> captures)
    {
        Success = success;
        Start = start;
        End = end;
        _input = input;
        Captures = captures;
    }
}
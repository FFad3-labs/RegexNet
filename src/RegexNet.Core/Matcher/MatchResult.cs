namespace RegexNet.Core.Matcher;

public sealed record MatchResult
{
    private readonly string _input;
    public bool Success { get; }
    public int Start { get; }
    public int Length { get; }
    public string Value => _input.Substring(Start, Length);

    public static readonly MatchResult NoMatch = new(false, -1, 0, "");

    public static MatchResult Match(int start, int length, string input)
        => new(true, start, length, input);

    private MatchResult(bool success, int start, int length, string input)
    {
        Success = success;
        Start = start;
        Length = length;
        _input = input;
    }
}
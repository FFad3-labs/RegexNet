namespace RegexNet.Core.Matcher;

public sealed class MatchOptions
{
    public static MatchOptions Default { get; } = new();

    public SelectionStrategy SelectionStrategy { get; init; } = SelectionStrategy.Greedy;
    public OverlapStrategy OverlapStrategy { get; init; } = OverlapStrategy.Disallow;
}
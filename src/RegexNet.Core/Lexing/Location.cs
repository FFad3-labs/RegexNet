namespace RegexNet.Core.Lexing;

public readonly record struct Location
{
    public int Start { get; }
    public int Length { get; }

    public int End => Start + Length;

    public Location(int start, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        Start = start;
        Length = length;
    }

    public static Location Create(int start, int length = 0) => new(start, length);
    public static Location FromBounds(int start, int end = 0) => new(start, end - start);

    public static Location Cover(IReadOnlyList<Location> locations)
    {
        var start = 0;
        var end = 0;
        foreach (var location in locations)
        {
            start = int.Min(start, location.Start);
            end = int.Max(end, location.End);
        }

        return FromBounds(start, end);
    }
}
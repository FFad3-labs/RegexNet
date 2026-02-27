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

    public static Location Create(int position, int length = 0) => new(position, length);
}
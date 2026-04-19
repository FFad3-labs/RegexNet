namespace RegexNet.Core.Matcher;

public readonly record struct Capture(int Start, int End)
{
    public int Length => End - Start;
};
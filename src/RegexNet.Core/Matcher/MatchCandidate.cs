namespace RegexNet.Core.Matcher;

public sealed record MatchCandidate(int Start, int End, CaptureCollection Captures);
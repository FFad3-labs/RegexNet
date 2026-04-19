using RegexNet.Core.NFA;

namespace RegexNet.Core.Matcher;

public readonly record struct PathContextKey(int End, State CurrentState, int FingerPrint);
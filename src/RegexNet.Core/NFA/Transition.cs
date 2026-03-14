namespace RegexNet.Core.NFA;

public abstract record Transition(State From, State To);

public sealed record EpsilonTransition(State From, State To) : Transition(From, To);

public sealed record CharacterTransition(State From, State To, char Symbol) : Transition(From, To);

public sealed record AnyCharacterTransition(State From, State To) : Transition(From, To);

public sealed record CharacterSetTransition(State From, State To, IReadOnlyCollection<char> Symbols)
    : Transition(From, To);
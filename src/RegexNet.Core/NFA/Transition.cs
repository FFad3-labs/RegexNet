namespace RegexNet.Core.NFA;

public abstract record Transition(State From, State To)
{
    public static EpsilonTransition Epsilon(State from, State to) => new(from, to);
    public static CharacterTransition Character(State from, State to, char symbol) => new(from, to, symbol);
    public static AnyCharacterTransition Any(State from, State to) => new(from, to);
    public static EnterGroupTransition EnterGroup(int id, State from, State to) => new(id, from, to);
    public static ExitGroupTransition ExitGroup(int id, State from, State to) => new(id, from, to);
};

public sealed record EnterGroupTransition(int Id, State From, State To) : EpsilonTransition(From, To);

public sealed record ExitGroupTransition(int Id, State From, State To) : EpsilonTransition(From, To);

public record EpsilonTransition(State From, State To) : Transition(From, To);

public sealed record CharacterTransition(State From, State To, char Symbol) : Transition(From, To);

public sealed record AnyCharacterTransition(State From, State To) : Transition(From, To);
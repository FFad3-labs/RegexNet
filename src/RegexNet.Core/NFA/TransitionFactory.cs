namespace RegexNet.Core.NFA;

public class TransitionFactory
{
    public EpsilonTransition Epsilon(State from, State to) => new(from, to);
    public CharacterTransition Character(State from, State to, char symbol) => new(from, to, symbol);
    public AnyCharacterTransition Any(State from, State to) => new(from, to);
}
using RegexNet.Core.Lexing;
using RegexNet.Core.NFA;
using RegexNet.Core.Parsing;

namespace RegexNet.Tests.NFA;

public class ThompsonNfaBuilderTests
{
    [Fact]
    public void BuildEmpty_ShouldCreateSingleEpsilonTransition()
    {
        //Arrange
        var ast = Node.Empty(Location.Create(0, 1));
        //Act
        var nfa = Nfa.Build(ast);
        //Assert

        Assert.Single(nfa.Transitions);
        var transition = Assert.IsType<EpsilonTransition>(nfa.Transitions.Single());
        Assert.Equal(nfa.Start, transition.From);
        Assert.Equal(nfa.End, transition.To);
    }
    
    [Fact]
    public void BuildLiteral_ShouldCreateSingleCharacterTransition()
    {
        //Arrange
        var ast = Node.Lit(Location.Create(0, 1), 'a');
        //Act
        var nfa = Nfa.Build(ast);
        //Assert

        Assert.Single(nfa.Transitions);
        var transition = Assert.IsType<CharacterTransition>(nfa.Transitions.Single());
        Assert.Equal(nfa.Start, transition.From);
        Assert.Equal(nfa.End, transition.To);
        Assert.Equal('a', transition.Symbol);
    }
}
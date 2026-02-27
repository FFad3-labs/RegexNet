using RegexNet.Core.Lexing;
using RegexNet.Core.Parsing;

namespace RegexNet.Tests.Parsing;

public class ParserTests
{
    [Fact]
    public void ParseShouldProduceEmptyNodeWhenPatternIsEmpty()
    {
        //Arrange
        //Act
        var ast = Parser.Parse("");
        //Assert
        Assert.Equal(new EmptyNode(Location.Create(0)), ast);
    }

    [Fact]
    public void ParseShouldProduceValidAst()
    {
        //Arrange
        //Act
        var ast = Parser.Parse("a");
        //Assert
        Assert.Equal(new LiteralNode(Location.Create(0, 1), 'a'), ast);
    }
}
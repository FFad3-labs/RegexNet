using RegexNet.Core.Lexing;
using RegexNet.Core.Parsing;

namespace RegexNet.Tests.Parsing;

public class ParserTests
{
    private static readonly Location Location = Location.Create(0);

    public record ParserCase(Token[] Tokens, Node Root);

    public static TheoryData<ParserCase> Cases =>
    [
        new ParserCase(
            [Token.Eof(0)],
            Node.Empty(Location.Create(0))
        ),


        new ParserCase(
            [Token.Lit(0, 'a'), Token.Lit(1, 'b'), Token.Eof(2)],
            Node.Concat(
            [
                Node.Lit(Location.Create(0, 1), 'a'),
                Node.Lit(Location.Create(1, 1), 'b')
            ])
        ),


        new ParserCase(
            [Token.Lit(0, 'a'), Token.Alt(1), Token.Lit(2, 'b'), Token.Eof(3)],
            Node.Alter(
            [
                Node.Lit(Location.Create(0, 1), 'a'),
                Node.Lit(Location.Create(2, 1), 'b')
            ])
        ),


        new ParserCase(
            [Token.Lit(0, 'a'), Token.Star(1), Token.Lit(2, 'b'), Token.Eof(3)],
            Node.Concat(
            [
                Node.Star(
                    Location.Create(1, 1),
                    Node.Lit(Location.Create(0, 1), 'a')),
                Node.Lit(Location.Create(2, 1), 'b')
            ])
        ),


        new ParserCase(
            [Token.Lit(0, 'a'), Token.Plus(1), Token.Lit(2, 'b'), Token.Eof(3)],
            Node.Concat(
            [
                Node.Plus(
                    Location.Create(1, 1),
                    Node.Lit(Location.Create(0, 1), 'a')),
                Node.Lit(Location.Create(2, 1), 'b')
            ])
        ),


        new ParserCase(
            [Token.Lit(0, 'a'), Token.Question(1), Token.Lit(2, 'b'), Token.Eof(3)],
            Node.Concat(
            [
                Node.Question(
                    Location.Create(1, 1),
                    Node.Lit(Location.Create(0, 1), 'a')),
                Node.Lit(Location.Create(2, 1), 'b')
            ])
        ),


        new ParserCase(
            [Token.Lit(0, 'a'), Token.Dot(1), Token.Lit(2, 'b'), Token.Eof(3)],
            Node.Concat(
            [
                Node.Lit(Location.Create(0, 1), 'a'),
                Node.Dot(Location.Create(1, 1)),
                Node.Lit(Location.Create(2, 1), 'b')
            ])
        )
    ];


    [Theory]
    [MemberData(nameof(Cases))]
    public void ParseShouldProduceValidAst(ParserCase @case)
    {
        //Arrange
        //Act
        var root = Parser.Parse(@case.Tokens);
        //Assert
        Assert.Equal(Shape(@case.Root),Shape(root));
    }
    

    private static string Shape(Node node)
        => node switch
        {
            AlterationNode alterationNode => $"Alter({string.Join(", ", alterationNode.Children.Select(Shape))})",
            ConcatenationNode concatenationNode =>
                $"Concat({string.Join(", ", concatenationNode.Children.Select(Shape))})",
            DotNode => $"Dot",
            PlusNode plusNode => $"Plus({Shape(plusNode.Inner)})",
            QuestionMarkNode questionMarkNode => $"Question({Shape(questionMarkNode.Inner)})",
            StarNode starNode => $"Star({Shape(starNode.Inner)})",
            LiteralNode literalNode => $"Lit('{literalNode.Value}')",
            Empty => "Empty",
            _ => throw new ArgumentOutOfRangeException(nameof(node))
        };
}
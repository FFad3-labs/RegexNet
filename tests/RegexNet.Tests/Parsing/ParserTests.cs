using RegexNet.Core.Lexing;
using RegexNet.Core.Parsing;

namespace RegexNet.Tests.Parsing;

public class ParserTests
{
    public record ParserCase(string Pattern, Node Root);

    public static IEnumerable<object[]> Cases =>
    [
        [new ParserCase("", Node.Empty(Location.Create(0)))],
        [
            new ParserCase("ab", Node.Concat(
                [
                    Node.Lit(Location.Create(0, 1), 'a'),
                    Node.Lit(Location.Create(1, 1), 'b')
                ]
            ))
        ],
        [
            new ParserCase("a|b", Node.Alter(
                [
                    Node.Lit(Location.Create(0, 1), 'a'),
                    Node.Lit(Location.Create(2, 1), 'b')
                ]
            ))
        ],
        [
            new ParserCase("a*b", Node.Concat(
                [
                    Node.Star(Location.Create(1, 1), Node.Lit(Location.Create(0, 1), 'a')),
                    Node.Lit(Location.Create(2, 1), 'b')
                ]
            ))
        ],
        [
            new ParserCase("a+b", Node.Concat(
                [
                    Node.Plus(Location.Create(1, 1), Node.Lit(Location.Create(0, 1), 'a')),
                    Node.Lit(Location.Create(2, 1), 'b')
                ]
            ))
        ],
        [
            new ParserCase("a?b", Node.Concat(
                [
                    Node.Question(Location.Create(1, 1), Node.Lit(Location.Create(0, 1), 'a')),
                    Node.Lit(Location.Create(2, 1), 'b')
                ]
            ))
        ],
        [
            new ParserCase("a.b", Node.Concat(
                [
                    Node.Lit(Location.Create(0, 1), 'a'),
                    Node.Dot(Location.Create(1, 1)),
                    Node.Lit(Location.Create(2, 1), 'b')
                ]
            ))
        ]
    ];

    [Theory]
    [MemberData(nameof(Cases))]
    public void ParseShouldProduceValidAst(ParserCase @case)
    {
        //Arrange
        //Act
        var root = Parser.Parse(@case.Pattern);
        //Assert
        AssertAstEquals(@case.Root, root);
    }

    private static void AssertAstEquals(Node expected, Node actual)
    {
        Assert.Equal(expected.GetType(), actual.GetType());
        Assert.Equal(expected.Location, actual.Location);

        switch (expected)
        {
            case AlterationNode e when actual is AlterationNode a:
                Assert.Equal(e.Children.Count, a.Children.Count);
                for (int i = 0; i < e.Children.Count; i++)
                    AssertAstEquals(e.Children[i], a.Children[i]);
                return;
            case ConcatenationNode e when actual is ConcatenationNode a:
                Assert.Equal(e.Children.Count, a.Children.Count);
                for (int i = 0; i < e.Children.Count; i++)
                    AssertAstEquals(e.Children[i], a.Children[i]);
                return;
            case LiteralNode e when actual is LiteralNode a:
                Assert.Equal(e.Value, a.Value);
                return;
            case StarNode e when actual is StarNode a:
                AssertAstEquals(e.Inner, a.Inner);
                return;
            case PlusNode e when actual is PlusNode a:
                AssertAstEquals(e.Inner, a.Inner);
                return;
            case QuestionMarkNode e when actual is QuestionMarkNode a:
                AssertAstEquals(e.Inner, a.Inner);
                return;
            case Empty e when actual is Empty a:
                return;
            case DotNode e when actual is DotNode a:
                return;
            default:
                throw new ArgumentOutOfRangeException(nameof(expected));
        }
    }
}
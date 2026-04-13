using RegexNet.Core.Lexing;

namespace RegexNet.Core.Parsing;

public class Parser
{
    private readonly IReadOnlyList<Token> _tokens;
    private int _pos;

    private Token Current() => _tokens[_pos];

    private Token Consume(TokenType type)
    {
        var token = Current();

        if (token.Type != type)
            throw new InvalidOperationException(
                $"Unexpected token, was {token.Type} expected {type} at {token.Location}");
        _pos++;
        return token;
    }

    public Parser(IReadOnlyList<Token> tokens)
    {
        _tokens = tokens;
    }

    public Node Parse()
    {
        var root = Current().Type == TokenType.EndOfFile
            ? Node.Empty(Current().Location)
            : ParseAlteration();

        Consume(TokenType.EndOfFile);
        return root;
    }

    private Node ParseAlteration()
    {
        var nodes = new List<Node>() { ParseConcatenation() };

        while (Current().Type == TokenType.Alter)
        {
            Consume(TokenType.Alter);
            nodes.Add(ParseConcatenation());
        }

        return nodes.Count == 1 ? nodes.Single() : Node.Alter(nodes.ToArray());
    }

    private static readonly HashSet<TokenType> ConcatenationBlackList =
    [
        TokenType.EndOfFile,
        TokenType.Alter,
        TokenType.CloseParen
    ];

    private Node ParseConcatenation()
    {
        var nodes = new List<Node>();

        do
        {
            nodes.Add(ParsePrimary());
        } while (!ConcatenationBlackList.Contains(Current().Type));

        return nodes.Count == 1 ? nodes.Single() : Node.Concat(nodes.ToArray());
    }

    private Node ParsePrimary()
    {
        var type = Current().Type;
        Node node = type switch
        {
            TokenType.OpenParen => ParseGroup(),
            TokenType.Literal => ParseLiteral(),
            TokenType.Dot => ParseDot(),
            _ => throw new ArgumentOutOfRangeException()
        };

        return ParseQuantifier(node);
    }

    private Node ParseGroup()
    {
        Console.WriteLine("parse group");
        var open = Consume(TokenType.OpenParen);
        var inner = ParseAlteration();
        var close = Consume(TokenType.CloseParen);
        var location = Location.FromBounds(open.Location.Start, close.Location.End);
        return Node.Group(location, inner);
    }

    private LiteralNode ParseLiteral()
    {
        var token = Consume(TokenType.Literal);
        return Node.Lit(token.Location, token.Value);
    }

    private DotNode ParseDot()
        => Node.Dot(Consume(TokenType.Dot).Location);

    private Node ParseQuantifier(Node inner)
        => Current().Type switch
        {
            TokenType.Star => ParseStar(inner),
            TokenType.Plus => ParsePlus(inner),
            TokenType.QuestionMark => ParseQuestionMark(inner),
            _ => inner
        };

    private QuestionMarkNode ParseQuestionMark(Node inner)
        => Node.Question(Consume(TokenType.QuestionMark).Location, inner);

    private PlusNode ParsePlus(Node inner)
        => Node.Plus(Consume(TokenType.Plus).Location, inner);

    private Node ParseStar(Node inner)
        => Node.Star(Consume(TokenType.Star).Location, inner);

    public static Node Parse(IReadOnlyList<Token> tokens)
        => new Parser(tokens).Parse();
}
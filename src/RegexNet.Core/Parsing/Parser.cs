using RegexNet.Core.Lexing;

namespace RegexNet.Core.Parsing;

public class Parser
{
    private readonly string _source;
    private readonly IReadOnlyList<Token> _tokens;
    private int _pos;

    private Token Current() => _tokens[_pos];

    private void Consume(TokenType type)
    {
        var token = Current();

        if (token.Type != type)
            throw new InvalidOperationException(
                $"Unexpected token, was {token.Type} expected {type} at {token.Location}");
        _pos++;
    }

    private Token Advance() => _tokens[_pos++];

    public Parser(string source, IReadOnlyList<Token> tokens)
    {
        _tokens = tokens;
        _source = source;
    }

    public Node Parse()
    {
        Node root = _tokens.Count == 1
            ? new EmptyNode(Current().Location)
            : ParseLiteral();

        Consume(TokenType.EndOfFile);
        return root;
    }

    private LiteralNode ParseLiteral()
    {
        var token = Advance();
        var pos = token.Location.Start;
        return new LiteralNode(token.Location, _source[pos]);
    }

    public static Node Parse(string source)
        => new Parser(source, Lexer.Tokenize(source)).Parse();
}
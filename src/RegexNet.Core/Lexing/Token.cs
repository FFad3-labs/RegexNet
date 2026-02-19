namespace RegexNet.Core.Lexing;

public readonly record struct Token(TokenType Type, int Position, int Length)
{
    public static Token EndOfFile(int position) => new(TokenType.EndOfFile, position, 0);
    public static Token Literal(int position) => new(TokenType.Literal, position, 1);
}
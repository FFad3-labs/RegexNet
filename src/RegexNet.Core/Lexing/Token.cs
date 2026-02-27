namespace RegexNet.Core.Lexing;

public readonly record struct Token(TokenType Type, Location Location)
{
    public static Token EndOfFile(int position) => new(TokenType.EndOfFile, Location.Create(position));
    public static Token Literal(int position) => new(TokenType.Literal, Location.Create(position, 1));
}
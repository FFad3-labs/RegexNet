namespace RegexNet.Core.Lexing;

public readonly record struct Token(TokenType Type, Location Location, char Value = '\0')
{
    public static Token Eof(int position) => new(TokenType.EndOfFile, Location.Create(position));
    public static Token Lit(int position, char value) => new(TokenType.Literal, L(position), value);
    public static Token Plus(int position) => new(TokenType.Plus, L(position));
    public static Token Alt(int position) => new(TokenType.Alter, L(position));
    public static Token Question(int position) => new(TokenType.QuestionMark, L(position));
    public static Token Dot(int position) => new(TokenType.Dot, L(position));
    public static Token Star(int position) => new(TokenType.Star, L(position));
    public static Token OpenParen(int position) => new(TokenType.OpenParen, L(position));
    public static Token CloseParen(int position) => new(TokenType.CloseParen, L(position));
    private static Location L(int pos, int len = 1) => Location.Create(pos, len);
}
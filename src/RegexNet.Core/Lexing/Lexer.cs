namespace RegexNet.Core.Lexing;

public class Lexer(string pattern)
{
    private readonly string _pattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
    private int _pos = 0;
    private readonly List<Token> _tokens = new();

    private bool IsAtEnd() => _pos >= _pattern.Length;
    private char Current() => _pattern[_pos];
    private char Advance() => _pattern[_pos++];
    private char Peek() => _pos + 1 >= _pattern.Length ? '\0' : _pattern[_pos + 1];

    public static IReadOnlyList<Token> Tokenize(string pattern)
    {
        var lexer = new Lexer(pattern);
        lexer.Tokenize();
        return lexer._tokens;
    }


    private void Tokenize()
    {
        while (TryGetNextToken(out var token))
            _tokens.Add(token);

        _tokens.Add(Token.EndOfFile(_pos));
    }

    private bool TryGetNextToken(out Token token)
    {
        if (IsAtEnd())
        {
            token = default;
            return false;
        }

        var start = _pos;
        var c = Advance();

        token = c switch
        {
            '+' => new Token(TokenType.Plus, Location.Create(start, 1)),
            '?' => new Token(TokenType.QuestionMark, Location.Create(start, 1)),
            '|' => new Token(TokenType.Alter, Location.Create(start, 1)),
            '.' => new Token(TokenType.Dot, Location.Create(start, 1)),
            '*' => new Token(TokenType.Star, Location.Create(start, 1)),
            _ => Token.Literal(start)
        };

        return true;
    }
}
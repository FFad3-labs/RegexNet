namespace RegexNet.Core.Lexing;

public class Lexer(string pattern)
{
    private readonly string _pattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
    private int _pos = 0;
    private readonly List<Token> _tokens = new();

    private bool IsAtEnd() => _pos >= _pattern.Length;
    private char Advance() => _pattern[_pos++];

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

        _tokens.Add(Token.Eof(_pos));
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
            '+' => Token.Plus(start),
            '?' => Token.Question(start),
            '|' => Token.Alt(start),
            '.' => Token.Dot(start),
            '*' => Token.Star(start),
            '(' => Token.OpenParen(start),
            ')' => Token.CloseParen(start),
            _ => Token.Lit(start, c)
        };

        return true;
    }
}
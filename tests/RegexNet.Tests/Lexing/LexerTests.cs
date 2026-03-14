using RegexNet.Core.Lexing;

namespace RegexNet.Tests.Lexing;

public class LexerTests
{
    public record LexerCase(string Pattern, Token[] Tokens);

    public static TheoryData<LexerCase> Cases =>
    [
        new("a", [Token.Lit(0, 'a'), Token.Eof(1)]),
        new("*", [Token.Star(0), Token.Eof(1)]),
        new("+", [Token.Plus(0), Token.Eof(1)]),
        new("|", [Token.Alt(0), Token.Eof(1)]),
        new("?", [Token.Question(0), Token.Eof(1)]),
        new(".", [Token.Dot(0), Token.Eof(1)]),
        new("", [Token.Eof(0)]),
    ];

    [Fact]
    public void Tokenize_ShouldReturnEndOfFile_WhenPatternIsEmpty()
    {
        //Arrange
        var pattern = "";
        //Act
        var token = Lexer.Tokenize(pattern);
        //Assert
        Assert.Single(token);
        Assert.Equal(TokenType.EndOfFile, token[0].Type);
    }

    [Fact]
    public void Tokenize_ShouldReturnValidNumberOfTokens()
    {
        //Arrange
        var pattern = "a|c?d";
        //Act
        var token = Lexer.Tokenize(pattern);
        //Assert
        Assert.Equal(pattern.Length + 1, token.Count);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Tokenize_ShouldReturnTokens(LexerCase @case)
    {
        //Arrange
        //Act
        var tokens = Lexer.Tokenize(@case.Pattern);
        //Assert
        Assert.Equal(@case.Tokens.Length,tokens.Count);
        Assert.Equal(@case.Tokens, tokens);
    }
}
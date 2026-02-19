using RegexNet.Core.Lexing;

namespace RegexNet.Tests.Lexing;

public class LexerTests
{
    public record LexerCase(string Pattern, TokenType Type, int Position = 0);

    public static IEnumerable<object[]> Cases =>
    [
        [new LexerCase("a", TokenType.Literal, 0)],
        [new LexerCase("*", TokenType.Star, 0)],
        [new LexerCase("+", TokenType.Plus, 0)],
        [new LexerCase("|", TokenType.Alter, 0)],
        [new LexerCase("?", TokenType.QuestionMark, 0)],
        [new LexerCase(".", TokenType.Dot, 0)],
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

    [Theory]
    [MemberData(nameof(Cases))]
    public void Tokenize_ShouldReturnTokens(LexerCase @case)
    {
        //Arrange
        //Act
        var token = Lexer.Tokenize(@case.Pattern);
        //Assert
        Assert.Equal(2, token.Count);
        Assert.Equal(@case.Type, token[0].Type);
        Assert.Equal(@case.Position, token[0].Position);
        Assert.Equal(TokenType.EndOfFile, token[1].Type);
        Assert.Equal(@case.Pattern.Length, token[1].Position);
    }
}
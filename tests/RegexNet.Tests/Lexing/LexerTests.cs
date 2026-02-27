using RegexNet.Core.Lexing;

namespace RegexNet.Tests.Lexing;

public class LexerTests
{
    public record LexerCase(string Pattern, TokenType Type, Location Location);

    public static IEnumerable<object[]> Cases =>
    [
        [new LexerCase("a", TokenType.Literal, Location.Create(0, 1))],
        [new LexerCase("*", TokenType.Star, Location.Create(0, 1))],
        [new LexerCase("+", TokenType.Plus, Location.Create(0, 1))],
        [new LexerCase("|", TokenType.Alter, Location.Create(0, 1))],
        [new LexerCase("?", TokenType.QuestionMark, Location.Create(0, 1))],
        [new LexerCase(".", TokenType.Dot, Location.Create(0, 1))],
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
        var token = Lexer.Tokenize(@case.Pattern);
        //Assert
        Assert.Equal(@case.Type, token[0].Type);
        Assert.Equal(@case.Location, token[0].Location);
        Assert.Equal(TokenType.EndOfFile, token[1].Type);
        Assert.Equal(@case.Pattern.Length, token[1].Location.Start);
    }
}
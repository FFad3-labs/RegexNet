using RegexNet.Core;

namespace RegexNet.Tests;

public class RegexEngineIntegrationTests
{
    [Theory]
    [InlineData("a", "a", true)]
    [InlineData("a", "b", false)]
    [InlineData(".", "b", true)]
    [InlineData("aa", "aa", true)]
    [InlineData("aa", "a", false)]
    [InlineData("(aa|bb)+", "aabb", true)]
    [InlineData("(aa|bb)+", "ab", false)]
    public void IsMatch_returns_expected_result(string pattern, string input, bool expected)
    {
        //Arrange
        var regex = RegexEngine.Compile(pattern);
        //Act
        var result = regex.IsMatch(input);
        //Assert
        Assert.Equal(expected, result);
    }
}
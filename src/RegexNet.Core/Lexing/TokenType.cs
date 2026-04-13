namespace RegexNet.Core.Lexing;

public enum TokenType
{
    EndOfFile = 0,
    Literal = 1,
    Star = 2,
    Plus = 3,
    QuestionMark = 4,
    Alter = 5,
    Dot = 6,
    OpenParen = 7,
    CloseParen = 8,
}
using RegexNet.Core.Lexing;
using RegexNet.Core.NFA;
using RegexNet.Core.Parsing;

namespace RegexNet.Core;

public static class RegexEngine
{
    public static CompiledRegex Compile(string pattern)
    {
        var tokens = Lexer.Tokenize(pattern);
        var ast = Parser.Parse(tokens);
        var nfa = Nfa.Build(ast);
        return new CompiledRegex(pattern, nfa);
    }
}
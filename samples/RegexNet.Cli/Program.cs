// See https://aka.ms/new-console-template for more information

using RegexNet.Core.Lexing;
using RegexNet.Core.Matcher;
using RegexNet.Core.NFA;
using RegexNet.Core.Parsing;

Console.WriteLine("Hello, World!");


var tokens = Lexer.Tokenize("a*");
var root = Parser.Parse(tokens);
var nfa = Nfa.Build(root);
var matcher = new NfaMatcher();
matcher.Match(nfa,"bbb");


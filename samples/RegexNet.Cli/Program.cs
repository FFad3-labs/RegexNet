// See https://aka.ms/new-console-template for more information

using RegexNet.Core;

Console.WriteLine("Hello, World!");

var regex = RegexEngine.Compile("(a|b)");
var matches = regex.Matches("aaacbbb");
foreach (var match in matches)
{
    Console.WriteLine($"{match.Start}\t{match.Length}\t{match.Value}");
}
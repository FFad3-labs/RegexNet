// See https://aka.ms/new-console-template for more information

using RegexNet.Core;

Console.WriteLine("Hello, World!");

var regex = RegexEngine.Compile("(aa|bb)+");
var matches = regex.Matches("aabbbabbaaabbb");
foreach (var match in matches)
{
    Console.WriteLine($"Match: {match.Start}-{match.End}\t{match.Length}");
    Console.WriteLine($"\tMatched: {match.Value}");
    foreach (var captureGroup in match.Captures)
    {
        Console.WriteLine($"\tGroup[{captureGroup.Key}]:");
        foreach (var capture in captureGroup.Value)
        {
            Console.WriteLine($"\t\tCapture: {capture.Start}-{capture.End}\t {capture.Length}");
        }
    }
}
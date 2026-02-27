using RegexNet.Core.Lexing;

namespace RegexNet.Core.Parsing;

public static class AstLocation
{
    public static Location Cover(IReadOnlyList<Node> nodes)
        => Location.Cover(nodes.Select(n => n.Location).ToList());
}
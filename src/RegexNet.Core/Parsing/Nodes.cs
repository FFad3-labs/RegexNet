using RegexNet.Core.Lexing;

namespace RegexNet.Core.Parsing;

public abstract record Node(Location Location);

public record EmptyNode(Location Location) : Node(Location);

public record LiteralNode(Location Location, char Value) : Node(Location);

public abstract record ConcatenationNode(IReadOnlyList<Node> Nodes);

public abstract record AlterationNode(IReadOnlyList<Node> Nodes);
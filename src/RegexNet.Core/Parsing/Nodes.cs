using RegexNet.Core.Lexing;

namespace RegexNet.Core.Parsing;

public abstract record Node(Location Location)
{
    public static Empty Empty(Location location) => new(location);
    public static LiteralNode Lit(Location location, char value) => new(location, value);
    public static ConcatenationNode Concat(params Node[] children) => new(children);
    public static AlterationNode Alter(params Node[] children) => new(children);
    public static DotNode Dot(Location location) => new(location);
    public static StarNode Star(Location location, Node inner) => new(location, inner);
    public static PlusNode Plus(Location location, Node inner) => new(location, inner);
    public static QuestionMarkNode Question(Location location, Node inner) => new(location, inner);
    public static GroupNode Group(int id, Location location, Node inner) => new(id, location, inner);
};

public record Empty(Location Location) : Node(Location);

public record LiteralNode(Location Location, char Value) : Node(Location);

public record ConcatenationNode(IReadOnlyList<Node> Children) : Node(AstLocation.Cover(Children));

public record AlterationNode(IReadOnlyList<Node> Children) : Node(AstLocation.Cover(Children));

public record DotNode(Location Location) : Node(Location);

public record StarNode(Location Location, Node Inner) : Node(Location);

public record PlusNode(Location Location, Node Inner) : Node(Location);

public record QuestionMarkNode(Location Location, Node Inner) : Node(Location);

public record GroupNode(int Id, Location Location, Node Inner) : Node(Location);
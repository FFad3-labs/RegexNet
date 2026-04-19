namespace RegexNet.Core.Matcher;

public class CaptureCollection
{
    public int FingerPrint { get; private set; }
    private readonly Dictionary<int, int> _openGroups = new();
    private readonly Dictionary<int, List<Capture>> _captures = new();

    public CaptureCollection()
    {
    }

    private CaptureCollection(int fingerPrint, Dictionary<int, int> openGroups, Dictionary<int, List<Capture>> captures)
    {
        FingerPrint = fingerPrint;
        _captures = captures;
        _openGroups = openGroups;
    }

    public void Open(int id, int start)
    {
        if (!_openGroups.TryAdd(id, start))
            throw new InvalidOperationException();

        FingerPrint = Mix(FingerPrint, id);
        FingerPrint = Mix(FingerPrint, start);
    }

    public void Close(int id, int end)
    {
        if (!_openGroups.TryGetValue(id, out var start))
            throw new KeyNotFoundException();

        var capture = new Capture(start, end);

        if (!_captures.TryGetValue(id, out var set))
            set = _captures[id] = [];

        set.Add(capture);

        _openGroups.Remove(id);
        FingerPrint = Mix(FingerPrint, id);
        FingerPrint = Mix(FingerPrint, end);
        FingerPrint = Mix(FingerPrint, start);
    }

    public CaptureCollection Clone()
    {
        var openGroups = _openGroups.ToDictionary(x => x.Key, x => x.Value);
        var captures = _captures.ToDictionary(x => x.Key, x => x.Value.ToList());
        return new CaptureCollection(FingerPrint, openGroups, captures);
    }

    private static int Mix(int current, int value)
    {
        unchecked
        {
            return (current * 31) ^ value;
        }
    }

    public IReadOnlyDictionary<int, IReadOnlyList<Capture>> ToSnapshot()
    {
        return _captures.ToDictionary(
            x => x.Key,
            x => (IReadOnlyList<Capture>)x.Value.ToArray()
        );
    }
}
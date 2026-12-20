namespace TheFootballExecutive.PlayerPage;

/// <summary>Our view stays on from player to player until the user closes it. FM makes a new page for every player.</summary>
public sealed class Following
{
    /// <summary>Seconds between two looks for the next player page: shortly after one was left, and otherwise.</summary>
    public const float Close = .02f, Rest = .5f, CloseFor = 2;
    public const int MaxUnsettled = 5;
    int unsettled;
    float since = float.MinValue;

    public bool On { get; private set; }
    public void Opened() => On = true;
    public void Settled() => unsettled = 0;
    /// <summary>FM rebuilt the page under our view.</summary>
    public void Unsettled() => unsettled++;

    public void Left(bool byUser, bool broken, float now)
    {
        since = now;
        if (byUser || broken || unsettled >= MaxUnsettled) On = false;
    }

    public float Every(float now) => On && now - since < CloseFor ? Close : Rest;
}

/// <summary>Counts what was made and what was let go: at rest both must be the same.</summary>
public sealed class Balance
{
    readonly SortedDictionary<string, (int Made, int Gone)> all = new(StringComparer.Ordinal);
    public void Made(string what, int n = 1) { all.TryGetValue(what, out var c); all[what] = (c.Made + n, c.Gone); }
    public void Gone(string what, int n = 1) { all.TryGetValue(what, out var c); all[what] = (c.Made, c.Gone + n); }
    public int Open(string what) => all.TryGetValue(what, out var c) ? c.Made - c.Gone : 0;
    public string Text() => string.Join(", ", all.Select(a => $"{a.Key} {a.Value.Made - a.Value.Gone} of {a.Value.Made}"));
}

/// <summary>The first opening does things for the first time, so it is told apart from the later ones.</summary>
public sealed class Openings
{
    readonly Times later = new();
    double? first;
    public void Add(double ms) { if (first == null) first = ms; else later.Add(ms); }
    static string N(double v) => v.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
    public string Text() => first is not { } f ? "none yet"
        : $"first {N(f)} ms" + (later.Count == 0 ? "" : $"; {later.Count} later ones: average {N(later.Average)}, worst {N(later.Worst)} ms");
}

/// <summary>One line per view: what came, and when. FM may send a value twice; the first one counts.</summary>
public sealed class Report(params string[] expected)
{
    readonly Dictionary<string, (string Value, double Ms)> came = new();

    /// <summary>True exactly once: when the last expected thing arrives.</summary>
    public bool Got(string what, string value, double ms)
    {
        if (!came.TryAdd(what, (value, ms))) return false;
        return expected.All(came.ContainsKey);
    }

    public string Text() => string.Join(", ", expected.Select(e => came.TryGetValue(e, out var c)
        ? $"{e} '{c.Value}' {c.Ms.ToString("0", System.Globalization.CultureInfo.InvariantCulture)} ms" : $"{e} no answer"));
}

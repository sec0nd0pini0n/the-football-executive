namespace TheFootballExecutive.PlayerPage;

/// <summary>Hides things and gives every one back its own earlier value. Nothing stays hidden because another failed.</summary>
public sealed class Cover<T, V>(Func<T, V> get, Action<T, V> set, V hidden) where T : class
{
    readonly List<(T Item, V Before)> kept = new();
    public bool Active => kept.Count > 0;

    public void Hide(IEnumerable<T> items)
    {
        if (Active) return;
        try
        {
            foreach (var item in items) { var before = get(item); kept.Add((item, before)); set(item, hidden); }
        }
        catch { Restore(); throw; }
    }

    /// <summary>False when something could not be given back.</summary>
    public bool Restore()
    {
        var all = true;
        foreach (var (item, before) in kept) try { set(item, before); } catch { all = false; }
        kept.Clear();
        return all;
    }
}

public static class PageRule
{
    public static bool MayStay(bool attached, bool samePage, bool samePlayer, bool busy) => attached && samePage && samePlayer && !busy;

    /// <summary>Only FM's plain person is ever asked for values: asking an edit session crashes FM.</summary>
    public static bool IsPerson(string? type) => type != null && type.EndsWith(".PersonReference", StringComparison.Ordinal);
}

/// <summary>What the screen says. A value that did not arrive is "not known", never a guess.</summary>
public static class Shown
{
    public const string NotKnown = "not known";
    public static string Count(string? raw) =>
        int.TryParse(raw?.Trim(), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : NotKnown;
    public static string Name(string? raw) =>
        string.IsNullOrWhiteSpace(raw) || raw.StartsWith("FM.", StringComparison.Ordinal) || raw.StartsWith("SI.", StringComparison.Ordinal) ? NotKnown : raw.Trim();
}

/// <summary>Lets go of requests and values only when FM's queue can no longer reach them. Doing it at once crashes FM.</summary>
public sealed class Later
{
    public const int Blind = 300, Sent = 2;
    sealed class Item { public int Since; public int? Out; public Action Release = () => { }; }
    readonly List<Item> items = new();
    public bool Any => items.Count > 0;

    public void Add(int frame, Action release) => items.Add(new() { Since = frame, Release = release });

    /// <summary>queueEmpty: null when the queue can't be read; then it waits Blind frames.</summary>
    public void Tick(int frame, Func<bool?> queueEmpty)
    {
        if (items.Count == 0) return;
        var empty = queueEmpty();
        foreach (var i in items) if (i.Out == null && frame > i.Since && (empty ?? frame - i.Since >= Blind)) i.Out = frame;
        while (items.Count > 0 && items[0].Out is int since && frame - since >= Sent)
        {
            var release = items[0].Release;
            items.RemoveAt(0);
            try { release(); } catch { }
        }
    }
}

public sealed class Times
{
    double total;
    public int Count { get; private set; }
    public double Worst { get; private set; }
    public double Average => Count == 0 ? 0 : total / Count;
    public void Add(double ms) { Count++; total += ms; if (ms > Worst) Worst = ms; }
}

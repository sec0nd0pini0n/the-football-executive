namespace TheFootballExecutive.PlayerPage;

/// <summary>Hides things and gives every one back its own earlier value. Nothing stays hidden because another failed.</summary>
public sealed class Cover<T, V>(Func<T, V> get, Action<T, V> set, V hidden, Func<V, V, bool>? same = null) where T : class
{
    readonly Func<V, V, bool> same = same ?? EqualityComparer<V>.Default.Equals;
    List<(T Item, V Before)> kept = new();
    public bool Active => kept.Count > 0;

    public void Hide(IEnumerable<T> items)
    {
        if (Active) return;
        try
        {
            foreach (var item in items) { var before = get(item); set(item, hidden); kept.Add((item, before)); }
        }
        catch { Restore(); throw; }
    }

    /// <summary>False when something is not as it was. That part is kept, so it can be tried again.</summary>
    public bool Restore()
    {
        var left = new List<(T, V)>();
        foreach (var (item, before) in kept)
            try { set(item, before); if (!same(get(item), before)) left.Add((item, before)); } catch { left.Add((item, before)); }
        kept = left;
        return kept.Count == 0;
    }

    /// <summary>Only for parts of a page that the game itself has thrown away.</summary>
    public void Forget() => kept.Clear();
}

public static class PageRule
{
    /// <summary>whole: our view is still on the page and FM has not added or removed parts of it.</summary>
    public static bool MayStay(bool attached, bool samePage, bool samePlayer, bool whole, bool busy) => attached && samePage && samePlayer && whole && !busy;

    /// <summary>Only FM's plain person is ever asked for values: asking an edit session crashes FM.</summary>
    public static bool IsPerson(string? type) => type != null && type.EndsWith(".PersonReference", StringComparison.Ordinal);
}

/// <summary>What the screen says. A value that did not arrive is "not known", never a guess.</summary>
public static class Shown
{
    public const string NotKnown = "not known";
    /// <summary>FM gives 0 or an odd number to a player without a shirt number.</summary>
    public static string Shirt(string? raw) => Count(raw) is var t && int.TryParse(t, out var n) && n is >= 1 and <= 99 ? t : NotKnown;
    public static string Count(string? raw) =>
        int.TryParse(raw?.Trim(), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : NotKnown;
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

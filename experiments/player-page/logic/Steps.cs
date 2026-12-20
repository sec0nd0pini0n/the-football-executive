using System.Globalization;

namespace TheFootballExecutive.PlayerPage;

/// <summary>Measures named steps to find out which one is slow. Writes a line only when something was slow, and never more than MaxLines.</summary>
/// <param name="clock">Milliseconds.</param>
public sealed class Steps(Func<double> clock, Action<string> write)
{
    /// <summary>One frame at 60 frames a second.</summary>
    public const double Slow = 16;
    public const int MaxLines = 30;
    const int MaxInFrame = 12;

    readonly Dictionary<string, Times> all = new();
    readonly List<(string Name, double Ms)> inFrame = new();
    double inner;      // time already counted for steps inside the running one
    bool frame;
    int lines;

    public void Do(string name, Action step)
    {
        var (start, outer) = (clock(), inner);
        inner = 0;
        try { step(); }
        finally
        {
            var whole = clock() - start;
            var own = whole - inner;
            inner = outer + whole;
            if (!all.TryGetValue(name, out var t)) all[name] = t = new Times();
            t.Add(own);
            if (frame) { if (inFrame.Count < MaxInFrame) inFrame.Add((name, own)); }
            else if (own >= Slow) Line($"{name} {N(own)} ms (outside our frame: a click or an answer of FM)");
        }
    }

    public void Frame(Action body, int number)
    {
        var start = clock();
        (frame, inner) = (true, 0);
        inFrame.Clear();
        try { body(); }
        finally
        {
            frame = false;
            var whole = clock() - start;
            if (whole >= Slow)
                Line($"frame {number}: {N(whole)} ms = {string.Join(" + ", inFrame.Select(s => $"{s.Name} {N(s.Ms)}"))}{(inFrame.Count > 0 ? " + " : "")}outside the steps {N(whole - inner)}");
            inner = 0;
        }
    }

    public string Summary() => string.Join("; ", all.OrderByDescending(a => a.Value.Worst).Select(a =>
        $"{a.Key} {a.Value.Count}x, average {N(a.Value.Average)}, worst {N(a.Value.Worst)}"));

    void Line(string text) { if (lines++ < MaxLines) write("[slow] " + text); }
    static string N(double ms) => ms.ToString(ms >= 100 ? "0" : "0.0", CultureInfo.InvariantCulture);
}

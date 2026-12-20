using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TheFootballExecutive.PlayerPage;

/// <summary>FM sends a name with a link hidden in the text: a control character, the coded link, a control character, the name.</summary>
public static class Names
{
    const int Longest = 100, LongestWord = 40;
    static readonly Regex Tag = new("<[^<>]{1,300}>", RegexOptions.Compiled);

    /// <summary>unwrap: FM's own function for taking the link out. Whatever is not clearly a name becomes "not known": code is never shown.</summary>
    public static string Read(string? raw, Func<string, string?> unwrap)
    {
        if (string.IsNullOrWhiteSpace(raw)) return Shown.NotKnown;
        string? text;
        try { text = unwrap(raw); } catch { return Shown.NotKnown; }
        if (text == null) return Shown.NotKnown;

        var clean = new StringBuilder();
        foreach (var c in Tag.Replace(text, ""))
            if (char.IsWhiteSpace(c)) { if (clean.Length > 0 && clean[^1] != ' ') clean.Append(' '); }
            else if (char.IsControl(c)) return Shown.NotKnown;   // part of a link is still there
            else if (c is not ('\u200b' or '\ufeff')) clean.Append(c);
        var name = clean.ToString().Trim();

        var isName = name.Length is > 0 and <= Longest && name.Any(char.IsLetter) && name.Split(' ').All(w => w.Length <= LongestWord)
            && !name.StartsWith("FM.", StringComparison.Ordinal) && !name.StartsWith("SI.", StringComparison.Ordinal);
        return isName ? name : Shown.NotKnown;
    }

    /// <summary>For the log: how the text is built, without the text itself.</summary>
    public static string Shape(string? raw)
    {
        if (string.IsNullOrEmpty(raw)) return "nothing";
        var parts = new List<string>(); var run = 0;
        void End() { if (run > 0) parts.Add(run + " characters"); run = 0; }
        foreach (var c in raw)
            if (char.IsControl(c)) { End(); parts.Add("U+" + ((int)c).ToString("X4", CultureInfo.InvariantCulture)); } else run++;
        End();
        return string.Join(", ", parts.Take(12));
    }
}

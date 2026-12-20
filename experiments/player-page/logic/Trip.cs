namespace TheFootballExecutive.PlayerPage;

/// <summary>What may be said about a page FM was asked to open. Only what was seen, never what was expected.</summary>
public static class Trip
{
    /// <summary>Seconds to wait before saying it was not seen.</summary>
    public const float Limit = 10;

    /// <summary>Null: keep looking.</summary>
    public static string? Verdict(bool seen, bool? samePlayer, double waited) => (seen, samePlayer) switch
    {
        (true, true) => "seen open, for the same player",
        (true, false) => "seen open, but for ANOTHER player",
        (true, null) when waited >= Limit => "seen open, its player could not be read",
        (false, _) when waited >= Limit => "NOT seen: not confirmed",
        _ => null,
    };
}

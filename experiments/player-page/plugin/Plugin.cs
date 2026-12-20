using System.Diagnostics;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace TheFootballExecutive.PlayerPage;

/// <summary>Proof of concept: one plain view inside FM's player page. See ../README.md. Not the design, not the final structure.</summary>
[BepInPlugin("thefootballexecutive.playerpagetest", "The Football Executive: player page test", Plugin.Version)]
public sealed class Plugin : BasePlugin
{
    public const string Version = "0.0.3";
    /// <summary>After this many errors the test gives FM's page back and stays off until FM starts again.</summary>
    const int MaxErrors = 3;
    static ManualLogSource log = null!;
    static readonly HashSet<string> told = new();
    static int errors;
    static bool off;
    static readonly Times frames = new();
    /// <summary>Finds out what is slow. Silent as long as nothing is.</summary>
    internal static readonly Steps Steps = new(Now, line => Say($"{line}; memory clean-ups of the mods meanwhile: {GC.CollectionCount(0) - cleanups}"));
    /// <summary>What our code made and let go in this session.</summary>
    internal static readonly Balance Balance = new();
    static int cleanups, after;
    static double slowest;
    static string afterWhat = "";

    internal static double Now() => Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency;

    /// <summary>FM draws our view after our own code has ended: the next frames show what that costs.</summary>
    internal static void WatchFrames(string what) { (afterWhat, after, slowest) = (what, 6, 0); }

    public override void Load()
    {
        log = Log;
        Say($"Player page test {Version}: waiting for a player page");
        AddComponent<FrameComponent>();
    }

    internal static void Say(string line) => log.LogInfo(line);

    /// <summary>No error of ours ever reaches FM.</summary>
    internal static bool Try(string where, Action action)
    {
        try { action(); return true; }
        catch (Exception e)
        {
            errors++;
            if (told.Add(where + e.Message)) log.LogWarning($"{where}: {e.GetType().Name}: {e.Message} | {(e.StackTrace ?? "").Split('\n').FirstOrDefault()?.Trim()}");
            return false;
        }
    }

    internal static void Frame()
    {
        var start = Now();
        cleanups = GC.CollectionCount(0);
        if (after > 0)
        {
            if (after < 6) slowest = Math.Max(slowest, Time.unscaledDeltaTime * 1000.0);   // the first one belongs to the time before
            if (--after == 0) Say($"[time] slowest of the 5 frames of FM after {afterWhat}: {slowest:0} ms");
        }
        Steps.Frame(Body, Time.frameCount);
        frames.Add(Now() - start);
        if (frames.Count % 18000 == 0) Say($"[time] per frame: average {frames.Average:0.0000} ms, worst {frames.Worst:0.0} ms over {frames.Count} frames");
    }

    static readonly Action Body = () =>
    {
        Try("release", Requests.Tick);
        if (!off)
        {
            if (!Try("page", PlayerPage.Tick)) Try("back after an error", () => PlayerPage.Leave("an error", broken: true));
            if (errors >= MaxErrors)
            {
                off = true;
                Try("switch off", () => PlayerPage.Leave("too many errors", broken: true));
                Try("switch off", PlayerPage.DropOffer);
                log.LogWarning("Switched off after errors: FM's own page is back. Start FM again to retry.");
            }
        }
        else Try("giving back", PlayerPage.Retry);
    };
}

public sealed class FrameComponent : MonoBehaviour
{
    public FrameComponent(IntPtr ptr) : base(ptr) { }
    public void Update() => Plugin.Frame();
}

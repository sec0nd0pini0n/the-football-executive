using System.Diagnostics;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace TheFootballExecutive.PlayerPage;

/// <summary>Proof of concept: one plain view inside FM's player page. See ../README.md. Not the design, not the final structure.</summary>
[BepInPlugin("thefootballexecutive.playerpagetest", "The Football Executive: player page test", "0.0.1")]
public sealed class Plugin : BasePlugin
{
    /// <summary>After this many errors the test gives FM's page back and stays off until FM starts again.</summary>
    const int MaxErrors = 3;
    static ManualLogSource log = null!;
    static readonly HashSet<string> told = new();
    static int errors;
    static bool off;
    static readonly Times frames = new();

    public override void Load()
    {
        log = Log;
        Say("Player page test 0.0.1: waiting for a player page");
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
        var start = Stopwatch.GetTimestamp();
        Try("release", Requests.Tick);
        if (!off)
        {
            Try("page", PlayerPage.Tick);
            if (errors >= MaxErrors)
            {
                off = true;
                Try("switch off", () => PlayerPage.Leave("too many errors"));
                log.LogWarning("Switched off after errors: FM's own page is back. Start FM again to retry.");
            }
        }
        frames.Add((Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency);
        if (frames.Count % 18000 == 0) Say($"[time] per frame: average {frames.Average:0.0000} ms, worst {frames.Worst:0.0} ms over {frames.Count} frames");
    }
}

public sealed class FrameComponent : MonoBehaviour
{
    public FrameComponent(IntPtr ptr) : base(ptr) { }
    public void Update() => Plugin.Frame();
}

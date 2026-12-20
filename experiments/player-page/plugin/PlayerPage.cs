using FM.UI;
using SI.Bindable;
using SI.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using Panel = SI.Bindable.Panel;

namespace TheFootballExecutive.PlayerPage;

/// <summary>Finds FM's player page, offers a switch on it, and swaps FM's content for ours and back.</summary>
internal static class PlayerPage
{
    const string PageName = "PlayerReport", ContractName = "PlayerContractCard";
    /// <summary>FM's own number for its contract page (a reading page, not a negotiation).</summary>
    const string ContractPage = "c189a411fa71fde46b2950f12e96a2e8";
    const float LookEvery = 0.5f, CheckEvery = 0.1f;
    const int MaxRetries = 10;

    static readonly Il2CppSystem.Collections.Generic.List<Panel> open = new();
    static readonly Cover<VisualElement, StyleEnum<DisplayStyle>> cover = new(e => e.style.display, (e, v) => e.style.display = v, DisplayStyle.None,
        (a, b) => a.keyword == b.keyword && a.value == b.value);
    static readonly List<TypedValue> given = new();   // handed to FM with a page: FM may keep it, so it is never thrown away
    static Panel? page;
    static Button? offer;      // one for the whole session
    static View? view;
    static Bindings.Key shownKey;
    static int shownParts;
    static float now, next, nextRetry;
    static int swaps, restores, retries;
    static ContinueManagerModule? busyFlags;
    static float nextFlags;

    // the last page FM was asked to open
    static TypedValue? tripPlayer;
    static string tripName = "";
    static float tripSince;
    static bool tripSeen;

    public static void Tick()
    {
        now = Time.unscaledTime;   // a field, so that nothing is created in every frame
        view?.Tick(now);
        if (view != null && page?.panel == null) { Leave("FM closed the page"); return; }   // every frame: FM reuses its pages
        Retry();
        if (now < next) return;
        next = now + (view != null || (tripPlayer != null && !tripSeen) ? CheckEvery : LookEvery);

        if (view != null) { Plugin.Steps.Do("check our page", Check); return; }
        if (tripPlayer != null) Plugin.Steps.Do("look for the contract page", FollowTrip);
        Plugin.Steps.Do("look for a player page", Look);
    }

    static void Check()
    {
        var key = page!.Key;
        var player = Given(key, "player");
        var (samePage, samePlayer, busy) = (key.Equals(shownKey), player != null && player.Equals(view!.Player), Busy());
        var whole = view!.Root.panel != null && page.hierarchy.childCount == shownParts;
        if (!PageRule.MayStay(true, samePage, samePlayer, whole, busy))
            Leave($"same page {samePage}, same player {samePlayer}, page as it was {whole}, FM processing {busy}");
    }

    static void Look()
    {
        var found = Find(PageName);
        if (found != null && ReferenceEquals(page, found) && offer?.Label.parent != null) return;
        DropOffer();
        page = found;
        if (found == null || cover.Active || Busy() || Given(found.Key, "player") == null) return;
        Plugin.Steps.Do("put the switch on the page", () =>
        {
            if (offer == null)
            {
                offer = new Button("Test view", Show);
                var s = offer.Label.style;
                (s.position, s.right, s.bottom) = (Position.Absolute, 12, 12);
            }
            found.hierarchy.Add(offer.Label);
        });
    }

    static Panel? Find(string name)
    {
        if (!ManualSingleton<PanelManager>.Exists()) return null;
        open.Clear();
        ManualSingleton<PanelManager>.Instance.GetAllOpenPanels(open);
        Panel? found = null;
        for (var i = 0; i < open.Count; i++)
            if (open[i] is { } p && p.PanelID is { } id && id.name == name && p.CurrentState == Panel.State.Active && p.panel != null)
                found = page != null && p.Pointer == page.Pointer ? page : p;
        open.Clear();
        return found;
    }

    static Bindings? Data() => GameSubsystems.Get<BindingSubsystem>();
    static Il2CppSystem.ReadOnlySpan<char> Span(string s) => Il2CppSystem.MemoryExtensions.AsSpan((Il2CppSystem.String)s);

    /// <summary>The person FM gave a page under this name. Null unless it is a plain person.</summary>
    static TypedValue? Given(Bindings.Key key, string under)
    {
        if (Data() is not { } bindings || !key.IsValid()) return null;
        var name = Span(under);
        var v = bindings.Get(ref key, ref name);
        return v != null && !v.IsNull && PageRule.IsPerson(v.DataType?.FullName) ? v : null;
    }

    static bool Busy()
    {
        if (busyFlags is null || !busyFlags)
        {
            if (now < nextFlags) return false;
            nextFlags = now + 30;   // looks through the scene: rarely, and only while a player page is open
            Plugin.Steps.Do("look through the scene for FM's busy flag", () => busyFlags = UnityEngine.Object.FindObjectOfType<ContinueManagerModule>());
            if (busyFlags is null || !busyFlags) return false;
        }
        return busyFlags.IsProcessing || busyFlags.IsLoading;
    }

    static void Show()
    {
        if (view != null || cover.Active || page == null || page.panel == null || Data() is not { } bindings || Given(page.Key, "player") is not { } player) return;
        var start = Plugin.Now();
        DropOffer();
        EndTrip();
        var shown = page;
        var fms = new List<VisualElement>();
        for (var i = 0; i < shown.hierarchy.childCount; i++) fms.Add(shown.hierarchy.ElementAt(i));
        try
        {
            shownKey = shown.Key;
            Plugin.Steps.Do("build our view", () => view = new View(bindings, player, shown.layout.height, () => Leave("button"), OpenContract));
            Plugin.Steps.Do("hide FM's content", () => cover.Hide(fms));
            shown.hierarchy.Add(view!.Root);
            shownParts = shown.hierarchy.childCount;
            Plugin.Steps.Do("ask FM for name, number and portrait", view.Start);
        }
        catch { Leave("could not be shown"); throw; }
        Plugin.Say($"[P2] view {++swaps} shown: {fms.Count} parts of FM's page hidden, {Plugin.Now() - start:0.0} ms");
        Plugin.WatchFrames("showing our view");
    }

    /// <summary>FM's page back, always in this order: FM's content first, then our own things.</summary>
    public static void Leave(string why)
    {
        DropOffer();
        if (view == null) return;
        var gone = view;
        view = null;
        var back = false;
        Plugin.Steps.Do("give FM's content back", () => back = cover.Restore());
        Plugin.Steps.Do("close our view", () => Plugin.Try("close view", gone.Close));
        var off = gone.Root.parent == null;
        if (back) restores++;
        (retries, nextRetry) = (0, Time.unscaledTime + .1f);
        Plugin.Say($"[P2] FM's page is back ({why}): every part has its earlier value {back}, our view is off the page {off}; {restores} of {swaps} so far");
        Plugin.Say("[time] " + Plugin.Steps.Summary());
        Plugin.WatchFrames("giving FM's page back");
        next = Time.unscaledTime + 0.2f;
    }

    /// <summary>A part that could not be given back is tried again. Until then no new view is offered.</summary>
    public static void Retry()
    {
        if (view != null || !cover.Active || Time.unscaledTime < nextRetry) return;
        nextRetry = Time.unscaledTime + .2f;
        if (cover.Restore()) { restores++; Plugin.Say($"[P2] the missing part of FM's page was given back, try {retries + 1}"); }
        else if (++retries >= MaxRetries)
        {
            Plugin.Say($"[P2] A part of FM's page could NOT be given back; FM still shows that page: {page?.panel != null}. Opening another page of FM should build it again.");
            cover.Forget();
        }
    }

    public static void DropOffer()
    {
        if (offer?.Label is { parent: not null } o) Plugin.Try("switch", o.RemoveFromHierarchy);
    }

    static void OpenContract()
    {
        if (view == null) return;
        var person = TypedValue.CreateCopyFrom(view.Player);
        given.Add(person);
        var name = view.PlayerName;
        Leave("opening FM's contract page");   // FM keeps and reuses its pages: it must get this one back whole
        Plugin.Say($"[P4] asking FM for {ContractName}, player: {name}");
        try { Plugin.Steps.Do("open FM's contract page", () => ManualSingleton<PanelManager>.Instance.Open(new AssetReferenceT<PanelID>(ContractPage), "person", person)); }
        catch { Plugin.Say("[P4] FM refused"); throw; }
        Plugin.Say("[P4] FM took the request without an error. Looking whether the page opens");
        (tripPlayer, tripName, tripSince, tripSeen) = (person, name, Time.unscaledTime, false);
    }

    static void FollowTrip()
    {
        var contract = Find(ContractName);
        if (tripSeen)   // now only waiting for the way back
        {
            if (contract == null && Find(PageName) is { } again && Given(again.Key, "player") is { } player)
            {
                Plugin.Say($"[P4] the contract page is closed and FM's player page is open again, for the same player: {player.Equals(tripPlayer!)}");
                EndTrip();
            }
            else if (now - tripSince > 120) EndTrip();
            return;
        }
        bool? same = contract != null && Given(contract.Key, "person") is { } p ? p.Equals(tripPlayer!) : null;
        if (Trip.Verdict(contract != null, same, now - tripSince) is not { } verdict) return;
        Plugin.Say($"[P4] {ContractName}, player {tripName}: {verdict}, after {now - tripSince:0.0} s; our view is gone {view == null && !cover.Active}");
        if (contract == null) EndTrip(); else tripSeen = true;
    }

    /// <summary>The value itself stays in "given": FM may still use it.</summary>
    static void EndTrip() => (tripPlayer, tripSeen) = (null, false);
}

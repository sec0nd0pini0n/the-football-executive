using System.Diagnostics;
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
    const string PageName = "PlayerReport";
    /// <summary>FM's own number for its contract page (a reading page, not a negotiation).</summary>
    const string ContractPage = "c189a411fa71fde46b2950f12e96a2e8";
    const float LookEvery = 0.5f, CheckEvery = 0.1f;

    static readonly Il2CppSystem.Collections.Generic.List<Panel> open = new();
    static readonly Cover<VisualElement, StyleEnum<DisplayStyle>> cover = new(e => e.style.display, (e, v) => e.style.display = v, DisplayStyle.None);
    static readonly List<TypedValue> given = new();   // handed to FM with a page: FM may keep it, so it is never thrown away
    static Panel? page;
    static VisualElement? offer;
    static View? view;
    static Bindings.Key shownKey;
    static TypedValue? shownPlayer;
    static float next;
    static int swaps;
    static ContinueManagerModule? busyFlags;
    static float nextFlags;

    public static void Tick()
    {
        var now = Time.unscaledTime;
        view?.Tick(now);
        if (view != null && page?.panel == null) { Leave("FM closed the page"); return; }   // every frame: FM reuses its pages
        if (now < next) return;
        next = now + (view != null ? CheckEvery : LookEvery);

        if (view != null)
        {
            var key = page!.Key;
            var player = Player(key);
            var (samePage, samePlayer, busy) = (key.Equals(shownKey), player != null && player.Equals(shownPlayer!), Busy(now));
            if (!PageRule.MayStay(true, samePage, samePlayer, busy)) Leave($"same page {samePage}, same player {samePlayer}, FM processing {busy}");
            return;
        }

        var found = Find();
        if (found != null && ReferenceEquals(page, found) && offer?.parent != null) return;
        DropOffer();
        page = found;
        if (found == null || Busy(now) || Player(found.Key) == null) return;
        offer = Button("Test view", () => Show());
        (offer.style.position, offer.style.right, offer.style.bottom) = (Position.Absolute, 12, 12);
        found.hierarchy.Add(offer);
    }

    static Panel? Find()
    {
        if (!ManualSingleton<PanelManager>.Exists()) return null;
        open.Clear();
        ManualSingleton<PanelManager>.Instance.GetAllOpenPanels(open);
        Panel? found = null;
        for (var i = 0; i < open.Count; i++)
            if (open[i] is { } p && p.PanelID is { } id && id.name == PageName && p.CurrentState == Panel.State.Active && p.panel != null)
                found = page != null && p.Pointer == page.Pointer ? page : p;
        open.Clear();
        return found;
    }

    static Bindings? Data() => GameSubsystems.Get<BindingSubsystem>();
    static Il2CppSystem.ReadOnlySpan<char> Span(string s) => Il2CppSystem.MemoryExtensions.AsSpan((Il2CppSystem.String)s);

    /// <summary>The player FM gave this page. Null unless it is a plain person.</summary>
    static TypedValue? Player(Bindings.Key key)
    {
        if (Data() is not { } bindings || !key.IsValid()) return null;
        var name = Span("player");
        var v = bindings.Get(ref key, ref name);
        return v != null && !v.IsNull && PageRule.IsPerson(v.DataType?.FullName) ? v : null;
    }

    static bool Busy(float now)
    {
        if (busyFlags is null || !busyFlags)
        {
            if (now < nextFlags) return false;
            nextFlags = now + 30;   // looks through the scene: rarely, and only while a player page is open
            busyFlags = UnityEngine.Object.FindObjectOfType<ContinueManagerModule>();
            if (busyFlags is null || !busyFlags) return false;
        }
        return busyFlags.IsProcessing || busyFlags.IsLoading;
    }

    static void Show()
    {
        if (view != null || page == null || Data() is not { } bindings || Player(page.Key) is not { } player) return;
        var start = Stopwatch.GetTimestamp();
        DropOffer();
        var shown = page;
        var fms = new List<VisualElement>();
        for (var i = 0; i < shown.hierarchy.childCount; i++) fms.Add(shown.hierarchy.ElementAt(i));
        try
        {
            shownKey = shown.Key;
            view = new View(bindings, player, () => Leave("button"), OpenContract);
            shownPlayer = view.Player;
            cover.Hide(fms);
            shown.hierarchy.Add(view.Root);
            view.Start();
        }
        catch { Leave("could not be shown"); throw; }
        Plugin.Say($"[P2] view {++swaps} shown: {fms.Count} parts of FM's page hidden, {(Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency:0.0} ms");
    }

    /// <summary>FM's page back, always in this order: FM's content first, then our own things.</summary>
    public static void Leave(string why)
    {
        DropOffer();
        if (view == null && !cover.Active) return;
        var back = cover.Restore();
        var gone = view;
        (view, shownPlayer) = (null, null);
        if (gone != null) Plugin.Try("close view", gone.Close);
        Plugin.Say($"[P2] FM's page is back ({why}){(back ? "" : ", but a part could not be given back")}");
        next = Time.unscaledTime + 0.2f;
    }

    static void DropOffer()
    {
        var o = offer; offer = null;
        if (o != null) Plugin.Try("switch", o.RemoveFromHierarchy);
    }

    static void OpenContract()
    {
        if (view == null) return;
        var person = TypedValue.CreateCopyFrom(view.Player);
        given.Add(person);
        Leave("opening FM's contract page");   // FM keeps and reuses its pages: it must get this one back whole
        ManualSingleton<PanelManager>.Instance.Open(new AssetReferenceT<PanelID>(ContractPage), "person", person);
        Plugin.Say("[P4] FM was asked for its contract page");
    }

    /// <summary>A plain text with a click. The callback is kept with it, so it can't be cleaned up while FM may still call it.</summary>
    internal static Label Button(string text, Action click)
    {
        var b = new Label(text) { pickingMode = PickingMode.Position };
        (b.style.color, b.style.backgroundColor, b.style.fontSize) = (Color.white, new Color(.16f, .22f, .18f), 14f);
        (b.style.alignSelf, b.style.marginTop) = (Align.FlexStart, 8);
        (b.style.paddingLeft, b.style.paddingRight, b.style.paddingTop, b.style.paddingBottom) = (12, 12, 8, 8);
        if (Letters() is { } font) b.style.unityFontDefinition = font;
        var up = (EventCallback<PointerUpEvent>)(Action<PointerUpEvent>)(e => Plugin.Try(text, () => { if (e.button != 0) return; e.StopPropagation(); click(); }));
        callbacks.Add(up);
        b.RegisterCallback(up, TrickleDown.NoTrickleDown);
        return b;
    }
    static readonly List<EventCallback<PointerUpEvent>> callbacks = new();

    /// <summary>A font of the computer. No font file is shipped and FM's is not touched.</summary>
    internal static StyleFontDefinition? Letters()
    {
        if (letters is not null || lettersTried) return letters;
        lettersTried = true;
        var font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        if (font == null) return null;
        font.hideFlags = HideFlags.HideAndDontSave;
        return letters = new StyleFontDefinition(FontDefinition.FromFont(font));
    }
    static StyleFontDefinition? letters;
    static bool lettersTried;
}

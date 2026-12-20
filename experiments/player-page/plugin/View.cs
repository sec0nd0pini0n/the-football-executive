using SI.Bindable;
using SI.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UIElements;

namespace TheFootballExecutive.PlayerPage;

/// <summary>The plain test view: name, face, one number, two buttons.</summary>
internal sealed class View
{
    /// <summary>FM's own number for its "PersonPicture" layout. FM decides which face it shows; no facepack folder is read here.</summary>
    const string FaceLayout = "a3126e03e5bea6348ba86f23b5c5d7de";
    static int count;

    public readonly VisualElement Root = new() { name = "tfe-player-page-test" };
    public readonly TypedValue Player;
    readonly Bindings bindings;
    readonly Requests requests;
    readonly Label name = Text("...", 28), number = Text("...", 18), face = Text("Face: loading", 12);
    readonly VisualElement frame = new();
    BindingRoot? faceRoot;
    Bindings.Key faceKey;
    AsyncOperationHandle<VisualTreeAsset>? layout;
    bool faceChecked, closed;
    bool faceMissing;
    float started, faceAt;

    public View(Bindings bindings, TypedValue player, Action back, Action contract)
    {
        this.bindings = bindings;
        requests = new Requests(bindings);
        Player = requests.Copy(player);
        var s = Root.style;
        (s.position, s.left, s.right, s.top, s.bottom) = (Position.Absolute, 0, 0, 0, 0);
        s.backgroundColor = new Color(.067f, .082f, .071f);
        (s.paddingLeft, s.paddingTop) = (32, 32);
        (frame.style.width, frame.style.height, frame.style.marginTop, frame.style.marginBottom) = (260, 310, 16, 4);
        foreach (var e in new VisualElement[] { name, number, frame, face, PlayerPage.Button("Open FM's contract page", contract), PlayerPage.Button("Back to FM's page", back) }) Root.Add(e);
    }

    static Label Text(string text, float size)
    {
        var l = new Label(text);
        (l.style.color, l.style.fontSize) = (Color.white, size);
        if (PlayerPage.Letters() is { } font) l.style.unityFontDefinition = font;
        return l;
    }

    /// <summary>Called once the view is on the page.</summary>
    public void Start()
    {
        started = Time.unscaledTime;
        requests.Ask(Player, "Name", v => { name.text = Shown.Name(v); Plugin.Say($"[P1] name arrived: {name.text != Shown.NotKnown}, after {(Time.unscaledTime - started) * 1000:0} ms"); });
        requests.Ask(Player, "ClubAppearancesThisSeason", v => { number.text = "Club appearances this season: " + Shown.Count(v); Plugin.Say($"[number] arrived: {Shown.Count(v) != Shown.NotKnown}"); });
        layout = Addressables.LoadAssetAsync<VisualTreeAsset>((Il2CppSystem.String)FaceLayout);
    }

    public void Tick(float now)
    {
        if (closed) return;
        if (faceRoot == null && !faceMissing && layout is { } l && l.IsDone)
        {
            if (l.Status != AsyncOperationStatus.Succeeded || l.Result == null) { faceMissing = true; face.text = "Face: FM's layout was not found"; Plugin.Say("[P3] FM's face layout was not found"); }
            else if (!Plugin.Try("face", () => PutFace(l.Result, now))) { faceMissing = true; face.text = "Face: FM's layout could not be used"; }
        }
        if (faceRoot != null && !faceChecked && now - faceAt > 3) { faceChecked = true; CheckFace(); }
        if (now - started > 5)
        {
            if (name.text == "...") { name.text = Shown.NotKnown; Plugin.Say("[P1] no name after 5 s"); }
            if (number.text == "...") { number.text = "Club appearances this season: " + Shown.NotKnown; Plugin.Say("[number] no answer after 5 s"); }
        }
    }

    void PutFace(VisualTreeAsset asset, float now)
    {
        var root = new BindingRoot();
        root.style.flexGrow = 1;
        asset.CloneTree(root);
        frame.Add(root);
        var node = Span("tfe-player-page-test" + ++count);
        faceKey = bindings.Create(ref node);
        var person = Span("person");
        bindings.Set(ref faceKey, ref person, Player, Bindings.NodeFlags.None, (Bindings.SetFlags)0);   // 0: only for this layout, never passed on to the game
        faceRoot = root;
        faceAt = now;
        root.Bind(ref faceKey);
    }

    /// <summary>Says in the log what picture FM put there, so the result does not rest on looks alone.</summary>
    void CheckFace()
    {
        var found = new List<string>();
        Walk(faceRoot!, 0, e =>
        {
            if (e.TryCast<SIImage>() is not { } image) return;
            var texture = image.resolvedStyle.backgroundImage.texture;
            var sprite = image.resolvedStyle.backgroundImage.sprite;
            found.Add($"{image.name}: {(texture != null ? $"texture {texture.width}x{texture.height}" : sprite != null ? $"sprite {sprite.rect.width:0}x{sprite.rect.height:0}" : "no background")}, on screen {image.worldBound.width:0}x{image.worldBound.height:0}");
        });
        face.text = "Face: from FM's own portrait layout";
        Plugin.Say("[P3] " + (found.Count == 0 ? "no picture part in FM's layout" : string.Join("; ", found)));
    }

    static void Walk(VisualElement e, int depth, Action<VisualElement> see)
    {
        see(e);
        if (depth < 20) for (var i = 0; i < e.hierarchy.childCount; i++) Walk(e.hierarchy.ElementAt(i), depth + 1, see);
    }

    static Il2CppSystem.ReadOnlySpan<char> Span(string s) => Il2CppSystem.MemoryExtensions.AsSpan((Il2CppSystem.String)s);

    public void Close()
    {
        if (closed) return;
        closed = true;
        // every step on its own: one that fails must not keep the next from happening
        if (faceRoot != null) Plugin.Try("face off", () => faceRoot.Unbind(true));
        Plugin.Try("view off", Root.RemoveFromHierarchy);
        Plugin.Try("values off", requests.Release);
        if (layout is { } l) Plugin.Try("layout off", () => { if (l.IsValid()) Addressables.Release(l); });
    }
}

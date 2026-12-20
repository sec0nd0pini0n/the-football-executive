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
    const float NoAnswer = 5, FaceLimit = 15, FaceEvery = .25f;
    static readonly List<TypedValue> faces = new();   // FM's data keeps these: never thrown away, so FM can't meet a dead one
    static int count, shapes;

    public readonly VisualElement Root = new() { name = "tfe-player-page-test" };
    public readonly TypedValue Player;
    readonly Bindings bindings;
    readonly Requests requests;
    readonly Label name = Text("...", 28), number = Text("...", 18), face = Text("Portrait: loading", 12);
    readonly VisualElement frame = new();
    readonly Button contract, back;
    BindingRoot? faceRoot;
    AsyncOperationHandle<VisualTreeAsset>? layout;
    bool faceFound, closed, faceMissing, late;
    float started, nextFace;

    public string PlayerName => name.text == "..." ? Shown.NotKnown : name.text;

    public View(Bindings bindings, TypedValue player, float pageHeight, Action goBack, Action openContract)
    {
        this.bindings = bindings;
        requests = new Requests(bindings);
        Player = requests.Copy(player);
        var s = Root.style;
        (s.position, s.left, s.right, s.top, s.bottom) = (Position.Absolute, 0, 0, 0, 0);
        s.backgroundColor = new Color(.067f, .082f, .071f);
        (s.paddingLeft, s.paddingRight, s.paddingTop) = (32, 32, 32);
        name.style.whiteSpace = WhiteSpace.Normal;   // a long name goes on to a second line
        (frame.style.width, frame.style.height) = Portrait.Frame(pageHeight) is var f ? (f.Width, f.Height) : default;
        (frame.style.marginTop, frame.style.marginBottom, frame.style.flexShrink) = (16, 4, 0);
        (contract, back) = (new Button("Open FM's contract page", openContract), new Button("Back to FM's page", goBack));
        foreach (var e in new VisualElement[] { name, number, frame, face, contract.Label, back.Label }) Root.Add(e);
    }

    static Label Text(string text, float size)
    {
        var l = new Label(text);
        (l.style.color, l.style.fontSize) = (Color.white, size);
        if (Button.Font() is { } font) l.style.unityFontDefinition = font;
        return l;
    }

    /// <summary>Called once the view is on the page.</summary>
    public void Start()
    {
        started = Time.unscaledTime;
        requests.Ask(Player, "Name", v =>
        {
            var raw = v?.AsString();
            if (shapes++ < 5) Plugin.Say($"[P1] FM's name value: {v?.DataType?.FullName ?? "empty"}; its text: {Names.Shape(raw)}");
            name.text = Names.Read(raw, t => SI.Translation.EmbeddedDataUtilities.RemoveEmbeddedData(t));
            Plugin.Say($"[P1] name: {name.text}, after {Since()} ms");
        });
        requests.Ask(Player, "ClubAppearancesThisSeason", v =>
        {
            var n = Shown.Count(v?.AsString());
            number.text = "Club appearances this season: " + n;
            Plugin.Say($"[number] {n}, after {Since()} ms");
        });
        layout = Addressables.LoadAssetAsync<VisualTreeAsset>((Il2CppSystem.String)FaceLayout);
    }

    string Since() => ((Time.unscaledTime - started) * 1000).ToString("0");

    public void Tick(float now)
    {
        if (closed) return;
        if (faceRoot == null && !faceMissing && layout is { } l && l.IsDone)
        {
            var asset = l.Status == AsyncOperationStatus.Succeeded ? l.Result : null;
            if (asset == null || !Plugin.Try("portrait", () => Plugin.Steps.Do("portrait: build FM's layout", () => PutFace(asset))))
            {
                faceMissing = true;
                face.text = "Portrait: not available";
                Plugin.Say(asset == null ? "[P3] FM's portrait layout was not found" : "[P3] FM's portrait layout could not be used");
            }
        }
        if (faceRoot != null && !faceFound && now >= nextFace && now - started < FaceLimit)
        {
            nextFace = now + FaceEvery;
            Plugin.Steps.Do("portrait: look for the picture", LookAtFace);
        }
        if (late || now - started <= NoAnswer) return;
        late = true;
        if (name.text == "...") { name.text = Shown.NotKnown; Plugin.Say("[P1] no name after 5 s"); }
        if (number.text == "...") { number.text = "Club appearances this season: " + Shown.NotKnown; Plugin.Say("[number] no answer after 5 s"); }
        if (!faceFound && !faceMissing) { face.text = "Portrait: FM shows none"; Plugin.Say("[P3] no picture after 5 s"); }
    }

    void PutFace(VisualTreeAsset asset)
    {
        var root = new BindingRoot();
        root.style.flexGrow = 1;
        asset.CloneTree(root);
        frame.Add(root);
        faceRoot = root;
        Spread();
        var node = Span("tfe-player-page-test" + ++count);
        var key = bindings.Create(ref node);
        var under = Span("person");
        var person = TypedValue.CreateCopyFrom(Player);
        faces.Add(person);
        bindings.Set(ref key, ref under, person, Bindings.NodeFlags.None, (Bindings.SetFlags)0);   // 0: only for this layout, never passed on to the game
        root.Bind(ref key);
    }

    /// <summary>
    /// FM's layout holds three boxes for a picture (manager, player, unlicensed), one under the other, so each got a third of the height.
    /// Here they lie on top of each other, each as large as the frame. Which one is filled or hidden stays FM's choice.
    /// </summary>
    void Spread() => Walk(faceRoot!, 0, e =>
    {
        if (e.Pointer == faceRoot!.Pointer) return;
        var s = e.style;
        if (s.position.keyword == StyleKeyword.Undefined && s.position.value == Position.Absolute) return;
        (s.position, s.left, s.right, s.top, s.bottom) = (Position.Absolute, 0, 0, 0, 0);
    });

    void LookAtFace()
    {
        Spread();   // FM builds some boxes only when it needs them
        var found = new List<string>();
        var seen = false;
        Walk(faceRoot!, 0, e =>
        {
            if (e.TryCast<SIImage>() is not { } image) return;
            var (w, h) = image.sprite is { } s && s != null ? (s.rect.width, s.rect.height) : image.image is { } t && t != null ? (t.width, t.height) : (0f, 0f);
            if (w <= 0 || h <= 0) return;
            var box = image.layout;
            var visible = image.resolvedStyle.visibility == Visibility.Visible && box.width > 0 && box.height > 0;   // false also before FM has laid it out
            seen |= visible;
            var fit = Portrait.Fit(box.width, box.height, w, h);
            found.Add($"{image.name}: picture {w:0}x{h:0} in a box of {box.width:0}x{box.height:0}, shown {fit.Width:0}x{fit.Height:0} ({image.scaleMode}), visible {visible}");
        });
        if (!seen) return;
        faceFound = true;
        face.text = "Portrait: from FM";
        Plugin.Say($"[P3] after {Since()} ms: {string.Join("; ", found)}");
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
        Plugin.Try("buttons off", () => { contract.Drop(); back.Drop(); });
        Plugin.Try("values off", requests.Release);
        if (layout is { } l) Plugin.Try("layout off", () => { if (l.IsValid()) Addressables.Release(l); });
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace TheFootballExecutive.PlayerPage;

/// <summary>A plain text with a click.</summary>
internal sealed class Button
{
    public readonly Label Label;
    readonly EventCallback<PointerUpEvent> up;   // kept as long as FM may call it

    public Button(string text, Action click)
    {
        var b = Label = new Label(text) { pickingMode = PickingMode.Position };
        (b.style.color, b.style.backgroundColor, b.style.fontSize) = (Color.white, new Color(.16f, .22f, .18f), 14f);
        (b.style.alignSelf, b.style.marginTop) = (Align.FlexStart, 8);
        (b.style.paddingLeft, b.style.paddingRight, b.style.paddingTop, b.style.paddingBottom) = (12, 12, 8, 8);
        up = (EventCallback<PointerUpEvent>)(Action<PointerUpEvent>)(e => Plugin.Try(text, () =>
        {
            if (e.button != 0) return;
            e.StopPropagation();
            Plugin.Steps.Do("click " + text, click);
        }));
        b.RegisterCallback(up, TrickleDown.NoTrickleDown);
        Plugin.Balance.Made("clicks");
    }

    /// <summary>Not at once: the click that closes the view is still running inside this callback.</summary>
    public void Drop() => Requests.WhenSafe(() =>
    {
        Label.UnregisterCallback(up, TrickleDown.NoTrickleDown);
        Plugin.Balance.Gone("clicks");
    });
}

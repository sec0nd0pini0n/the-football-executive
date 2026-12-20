using UnityEngine.UIElements;

namespace TheFootballExecutive.PlayerPage;

/// <summary>
/// Our texts set no font, so they take over the one FM's page passes on to its parts. It is in memory already: nothing is loaded, made, searched for or shipped.
/// Opening a font of the computer took 461 ms in Version 2. Searching FM's page for a font took up to 32 ms per player in the first build of Version 3.
/// </summary>
internal static class Fonts
{
    static bool told;

    /// <summary>Writes down once which font that is.</summary>
    public static void Tell(Label label)
    {
        if (told) return;
        told = true;
        Plugin.Steps.Do("font: read its name", () => Plugin.Try("font", () =>
        {
            var f = label.resolvedStyle.unityFontDefinition;
            var asset = f.fontAsset;
            var font = f.font;
            if (font == null) font = label.resolvedStyle.unityFont;
            Plugin.Say($"[font] taken over from FM's page: {(asset != null ? asset.name : font != null ? font.name : "FM's standard font, without a name")}");
        }));
    }
}

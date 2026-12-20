namespace TheFootballExecutive.PlayerPage;

/// <summary>The size of the portrait. FM fills it; FM's own picture part fits the picture inside without cutting or stretching it.</summary>
public static class Portrait
{
    /// <summary>The shape facepacks use for FM: 260 x 310.</summary>
    public const float Width = 260, Height = 310;
    const float Lowest = 120, PartOfPage = .45f;

    public static (float Width, float Height) Frame(float pageHeight)
    {
        var h = pageHeight > 0 ? Math.Clamp(pageHeight * PartOfPage, Lowest, Height) : Height;   // NaN and 0: not laid out yet
        return (h * Width / Height, h);
    }

    /// <summary>The size a picture of any shape gets inside the frame. Used to check FM's result in the log.</summary>
    public static (float Width, float Height) Fit(float boxWidth, float boxHeight, float width, float height)
    {
        if (!(boxWidth > 0 && boxHeight > 0 && width > 0 && height > 0)) return (0, 0);
        var scale = Math.Min(boxWidth / width, boxHeight / height);
        return (width * scale, height * scale);
    }
}

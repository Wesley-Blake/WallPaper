namespace WallPaper;

public enum StyleEnum
{
    Centered, Tiled, Stretched, Fit, Fill, Span,
}
public static class StyleExtensions
{
    public static (string WallpaperStyle, string TileWallpaper) ToRegistryValues(this StyleEnum style)
    {
        return style switch
        {
            StyleEnum.Centered => ("0", "0"),
            StyleEnum.Tiled => ("0", "1"),
            StyleEnum.Stretched => ("2", "0"),
            StyleEnum.Fit => ("6", "0"),
            StyleEnum.Fill => ("10", "0"),
            StyleEnum.Span => ("22", "0"),
            _ => ("6", "0"), // Fit
        };
    }
}
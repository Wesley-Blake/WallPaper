//using System.ComponentModel;
namespace WallPaper;

public enum WallpaperTarget
{
    Desktop, LockScreen, Both,
}

internal class WallpaperService
{
    public static void ApplyDesktop(string imagePath, StyleEnum style)
    {
        if (imagePath.Length == 0) return;
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true);
        var (WallpaperStyle, TileWallpaper) = StyleExtensions.ToRegistryValues(style);
        key?.SetValue("WallpaperStyle", WallpaperStyle);
        key?.SetValue("TileWallpaper", TileWallpaper);
        NativeMethods.SystemParametersInfo(
                NativeFields.SPI_SETDESKWALLPAPER,
                0,
                imagePath,
                NativeFields.SPIF_UPDATEINIFILE | NativeFields.SPIF_SENDWININICHANGE
            );
    }
    public static async Task ApplyLockScreen(string imagePath)
    {
        if (imagePath.Length == 0) return;
        StorageFile file = await StorageFile.GetFileFromPathAsync(imagePath);
        await LockScreen.SetImageFileAsync(file);
    }
}
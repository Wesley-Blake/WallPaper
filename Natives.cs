namespace WallPaper
{
    public static class NativeFields
    {
        public const uint SPI_SETDESKWALLPAPER = 20; // 0x0014
        public const uint SPIF_UPDATEINIFILE = 0x01;
        public const uint SPIF_SENDWININICHANGE = 0x02;
    }
    internal static partial class NativeMethods
    {
        [LibraryImport("user32.dll", EntryPoint = "SystemParametersInfoW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
        //[return: MarshalAs(UnmanagedType.Bool)]
        internal static partial void SystemParametersInfo(uint uiAction, uint uiParam, string pvParam, uint fWinIni);
    }
}
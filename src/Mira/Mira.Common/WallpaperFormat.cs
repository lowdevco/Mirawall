using ICSharpCode.SharpZipLib.Zip;
using System.IO;

namespace Mira.Common
{
    /// <summary>
    /// Names used inside wallpaper packages. Mira names are preferred, Lively names keep existing wallpapers working.
    /// </summary>
    public static class WallpaperFormat
    {
        public const string Info = "MiraInfo.json";
        public const string InfoLocalization = "MiraInfo.loc.json";
        public const string Properties = "MiraProperties.json";
        public const string PropertiesLocalization = "MiraProperties.loc.json";

        public static readonly string PropertyListener = JsFunction("PropertyListener");
        public static readonly string SystemInformation = JsFunction("SystemInformation");
        public static readonly string CurrentTrack = JsFunction("CurrentTrack");
        public static readonly string AudioListener = JsFunction("AudioListener");
        public static readonly string PlaybackChanged = JsFunction("WallpaperPlaybackChanged");

        /// <summary>
        /// Path of a package file: the Mira name unless only the Lively one exists.
        /// </summary>
        public static string GetPath(string folder, string miraName)
        {
            var miraPath = Path.Combine(folder, miraName);
            var livelyPath = Path.Combine(folder, ToLively(miraName));
            return !File.Exists(miraPath) && File.Exists(livelyPath) ? livelyPath : miraPath;
        }

        public static bool IsPackage(string folder) => File.Exists(GetPath(folder, Info));

        public static bool IsPackage(ZipFile zip) => zip.FindEntry(Info, true) != -1 || zip.FindEntry(ToLively(Info), true) != -1;

        private static string ToLively(string miraName) => "Lively" + miraName.Substring("Mira".Length);

        // JS expression that picks whichever function the wallpaper defines, callable like a function name.
        private static string JsFunction(string name) => $"(typeof mira{name} === 'function' ? mira{name} : lively{name})";
    }
}

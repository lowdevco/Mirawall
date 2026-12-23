using Mira.Common.Helpers;
using Mira.Models.Enums;
using System;
using System.IO;

namespace Mira.Common
{
    public static class Constants
    {
        public static class CommonPaths
        {
            public static string AppDataDir { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ApplicationType.Name);
            public static string LogDir { get; } = Path.Combine(AppDataDir, "logs");
            public static string LogDirUI { get; } = Path.Combine(AppDataDir, "UI"); //temp use..
            public static string TempDir { get; } = Path.Combine(AppDataDir, "temp");
            public static string TempWebView2Dir { get; } = Path.Combine(AppDataDir, "WebView2");
            public static string TempVideoDir { get; } = Path.Combine(AppDataDir, "Mpv");
            public static string AppRulesPath { get; } = Path.Combine(AppDataDir, "AppRules.json");
            public static string WallpaperLayoutPath { get; } = Path.Combine(AppDataDir, "WallpaperLayout.json");
            public static string ScreenSaverLayoutPath { get; } = Path.Combine(AppDataDir, "ScreenSaverLayout.json");
            public static string UserSettingsPath { get; } = Path.Combine(AppDataDir, "Settings.json");
            public static string MusicAppExclusionRulesPath { get; } = Path.Combine(AppDataDir, "MusicAppExclusionRules.json");
            public static string WeatherSettingsPath { get; } = Path.Combine(AppDataDir, "WeatherSettings.json");
            public static string ThemeDir { get; } = Path.Combine(AppDataDir, "Themes");
            public static string ThemeCacheDir { get; } = Path.Combine(Path.GetTempPath(), "Mirawall", "themes");
            public static string CefRootCacheDir { get; } = Path.Combine(Path.GetTempPath(), "Mirawall", "CEF");
            public static string ScreenshotDir { get; } = Path.Combine(AppDataDir, "Screenshots");
        }

        /// <summary>
        /// To be combined with dynamic path Settings.WallpaperDir
        /// </summary>
        public static class CommonPartialPaths
        {
            public static string WallpaperInstallDir { get; } = "wallpapers";
            public static string WallpaperInstallTempDir { get; } = Path.Combine("SaveData", "wptmp");
            public static string WallpaperSettingsDir { get; } = Path.Combine("SaveData", "wpdata");
        }

        /// <summary>
        /// To be combined with Core base directory.
        /// </summary>
        public static class PlayerPartialPaths
        {
            public static string MpvDir { get; } = Path.Combine("plugins", "mpv");
            public static string MpvPath { get; } = Path.Combine(MpvDir, "mpv.exe");
            public static string YtDlpPath { get; } = Path.Combine(MpvDir, "yt-dlp.exe");
            public static string WebView2Dir { get; } = Path.Combine("plugins", "webview2");
            public static string WebView2Path { get; } = Path.Combine(WebView2Dir, "Mira.Player.WebView2.exe");
            public static string WmfDir { get; } = Path.Combine("plugins", "wmf");
            public static string WmfPath { get; } = Path.Combine(WmfDir, "Mira.Player.Wmf.exe");
            //public static string LibMpvExtDir { get; } = Path.Combine("plugins", "libMPVPlayer");
            //public static string LibMpvExtPath { get; } = Path.Combine(LibMpvExtDir, "libMPVPlayer.exe");
        }

        public static class MachineLearning
        {
            public static string BaseDir { get; } = Path.Combine(CommonPaths.AppDataDir, "ML");
            public static string MiDaSDir { get; } = Path.Combine(BaseDir, "Midas");
        }

        public static class SingleInstance
        {
            public static string UniqueAppName { get; } = "MIRAWALL:DESKTOPWALLPAPERSYSTEM";
            public static string PipeServerName { get; } = UniqueAppName + Environment.UserName; //backward compatibility < v1.9
            public static string GrpcPipeServerName { get; } = "Grpc_" + PipeServerName;
        }
        
        public static class ApplicationType
        {
            public static string Name { get; } = "Mirawall";
        }

        public static class Weather
        {
            //todo: make compile-time flag.
            public static string OpenWeatherMapAPIKey = string.Empty;
        }

        public static class AppDefaults
        {
            public static LivelyWebBrowser WebBrowser { get; } = LivelyWebBrowser.webview2;
            public static LivelyMediaPlayer VideoPlayer { get; } = LivelyMediaPlayer.mpv;
            public static LivelyPicturePlayer PicturePlayer { get; } = LivelyPicturePlayer.mpv;
            public static LivelyGifPlayer GifPlayer { get; } = LivelyGifPlayer.mpv;
        }
    }
}

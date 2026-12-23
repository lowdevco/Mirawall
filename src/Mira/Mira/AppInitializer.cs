using Mira.Common;
using Mira.Common.Extensions;
using Mira.Common.Helpers.Archive;
using Mira.Common.Helpers.Files;
using Mira.Common.Services;
using Mira.Models;
using Mira.Views;
using System;
using System.IO;

namespace Mira
{
    public class AppInitializer
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly IUserSettingsService userSettings;

        public AppInitializer(IUserSettingsService userSettings)
        {
            this.userSettings = userSettings;
        }

        public void Run()
        {
            CleanTempFiles();
            CreateRequiredDirectories();
            SetupWallpaperDirectories();
            HandleFirstRunOrUpdate(true);
        }

        private void CleanTempFiles()
        {
            try
            {
                // Clear temp files from previous run if any..
                FileUtil.EmptyDirectory(Constants.CommonPaths.TempDir);
                FileUtil.EmptyDirectory(Constants.CommonPaths.ThemeCacheDir);
                FileUtil.EmptyDirectory(Constants.CommonPaths.CefRootCacheDir);
                FileUtil.EmptyDirectory(Constants.CommonPaths.ScreenshotDir);
            }
            catch { /* Nothing to do */ }
        }

        private void CreateRequiredDirectories()
        {
            // If these fail, throw the exception and abort.
            Directory.CreateDirectory(Constants.CommonPaths.AppDataDir);
            Directory.CreateDirectory(Constants.CommonPaths.LogDir);
            Directory.CreateDirectory(Constants.CommonPaths.ThemeDir);
            Directory.CreateDirectory(Constants.CommonPaths.TempDir);
            Directory.CreateDirectory(Constants.CommonPaths.TempVideoDir);
            Directory.CreateDirectory(Constants.CommonPaths.ThemeCacheDir);
            Directory.CreateDirectory(Constants.CommonPaths.TempWebView2Dir);
            Directory.CreateDirectory(Constants.CommonPaths.ScreenshotDir);
            Directory.CreateDirectory(Constants.CommonPaths.CefRootCacheDir);
        }

        private void SetupWallpaperDirectories()
        {
            try
            {
                CreateWallpaperDir(userSettings.Settings.WallpaperDir);
            }
            catch (Exception ex)
            {
                Logger.Error($"Wallpaper directory setup failed: {ex.Message}, falling back to default.");
                userSettings.Settings.WallpaperDir = Path.Combine(Constants.CommonPaths.AppDataDir, "Library");
                CreateWallpaperDir(userSettings.Settings.WallpaperDir);
                userSettings.Save<SettingsModel>();
            }
        }

        private void HandleFirstRunOrUpdate(bool showSplash)
        {
            // Install any new asset collection if present, do this before restoring wallpaper incase wallpaper is updated.
            if (userSettings.Settings.IsUpdated || userSettings.Settings.IsFirstRun)
            {
                SplashWindow spl = null;
                if (showSplash)
                {
                    spl = new SplashWindow(0, 500);
                    spl.Show();
                }

                InstallWallpaperBundles();
                SetupWallpaperDefaults();

                spl?.Close();
            }
        }

        private void InstallWallpaperBundles()
        {
            // Install default wallpapers or updates.
            var maxWallpaper = ZipExtract.ExtractAssetBundle(userSettings.Settings.WallpaperBundleVersion,
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bundle", "wallpapers"),
                Path.Combine(userSettings.Settings.WallpaperDir, Constants.CommonPartialPaths.WallpaperInstallDir));
            var maxTheme = ZipExtract.ExtractAssetBundle(userSettings.Settings.ThemeBundleVersion,
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bundle", "themes"),
                Path.Combine(Constants.CommonPaths.ThemeDir));
            if (maxTheme != userSettings.Settings.ThemeBundleVersion || maxWallpaper != userSettings.Settings.WallpaperBundleVersion)
            {
                userSettings.Settings.WallpaperBundleVersion = maxWallpaper;
                userSettings.Settings.ThemeBundleVersion = maxTheme;
                userSettings.Save<SettingsModel>();
            }
        }

        private void SetupWallpaperDefaults()
        {
            try
            {
                // Default media wallpaper LivelyProperty configuration.
                var assetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Plugins", "Mpv");
                var livelyPropertyPath = Path.Combine(assetDir, WallpaperFormat.Properties);
                var livelyPropertyLocPath = Path.Combine(assetDir, WallpaperFormat.PropertiesLocalization);

                if (File.Exists(livelyPropertyPath))
                    File.Copy(livelyPropertyPath, Path.Combine(Constants.CommonPaths.TempVideoDir, WallpaperFormat.Properties), true);
                if (File.Exists(livelyPropertyLocPath))
                    File.Copy(livelyPropertyLocPath, Path.Combine(Constants.CommonPaths.TempVideoDir, WallpaperFormat.PropertiesLocalization), true);
            }
            catch { /* Nothing to do */ }
        }

        private static void CreateWallpaperDir(string baseDirectory)
        {
            Directory.CreateDirectory(Path.Combine(baseDirectory, Constants.CommonPartialPaths.WallpaperInstallDir));
            Directory.CreateDirectory(Path.Combine(baseDirectory, Constants.CommonPartialPaths.WallpaperInstallTempDir));
            Directory.CreateDirectory(Path.Combine(baseDirectory, Constants.CommonPartialPaths.WallpaperSettingsDir));
        }
    }
}

using Mira.Common.Services;
using Mira.Core;
using Mira.Models;
using Mira.Models.Enums;
using System;
using System.Drawing;

namespace Mira.Factories
{
    public interface IWallpaperPluginFactory
    {
        IWallpaper CreateWallpaper(LibraryModel model,
            DisplayMonitor display,
            WallpaperArrangement arrangement,
            bool isWindowed = false);
        IWallpaper CreateDwmThumbnailWallpaper(
            LibraryModel model,
            IntPtr thumbnailSrc,
            Rectangle targetRect,
            DisplayMonitor display);
    }
}
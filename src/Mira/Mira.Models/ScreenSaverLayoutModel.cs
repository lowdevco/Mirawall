using Mira.Models.Enums;
using System.Collections.Generic;

namespace Mira.Models
{
    public class ScreenSaverLayoutModel
    {
        public WallpaperArrangement Layout { get; set; }
        public List<WallpaperLayoutModel> Wallpapers { get; set; }
    }
}

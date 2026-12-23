using Mira.Models.Enums;
using System;

namespace Mira.Common.Services
{
    public interface IResourceService
    {
        event EventHandler<string> CultureChanged;

        string GetString(string resource);
        string GetString(WallpaperType type);
        void SetCulture(string name);
        void SetSystemDefaultCulture();
    }
}

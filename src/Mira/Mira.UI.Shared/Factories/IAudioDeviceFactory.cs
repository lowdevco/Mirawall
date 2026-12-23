using Mira.Models;
using System.Collections.Generic;

namespace Mira.UI.Shared.Factories;

public interface IAudioDeviceFactory
{
    AudioDevice GetDefaultRenderDevice();
    IEnumerable<AudioDevice> GetRenderDevices();
    AudioDevice? GetDeviceById(string id);
}
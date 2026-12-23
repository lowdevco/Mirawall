using Mira.Models.Services;
using System;

namespace Mira.Common.Services
{
    public interface IHardwareUsageService
    {
        event EventHandler<HardwareUsageEventArgs> HWMonitor;

        void Start();
        void Stop();
    }
}
using System;

namespace Mira.Common.Services
{
    public interface IAudioVisualizerService : IDisposable
    {
        event EventHandler<double[]> AudioDataAvailable;
        void Start(string deviceId = null);
        void Stop();
    }
}

using Mira.Models.Services;
using System;

namespace Mira.Models.Message
{
    [Serializable]
    public class LivelySystemInformation : IpcMessage
    {
        public HardwareUsageEventArgs Info { get; set; }
        public LivelySystemInformation() : base(MessageType.cmd_reload)
        {
        }
    }
}

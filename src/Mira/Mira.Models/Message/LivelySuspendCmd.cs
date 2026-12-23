using System;

namespace Mira.Models.Message
{
    [Serializable]
    public class LivelySuspendCmd : IpcMessage
    {
        public LivelySuspendCmd() : base(MessageType.cmd_suspend)
        {
        }
    }
}

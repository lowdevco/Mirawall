using System;

namespace Mira.Common.Services
{
    public interface IDispatcherService
    {
        bool TryEnqueue(Action action);
    }
}

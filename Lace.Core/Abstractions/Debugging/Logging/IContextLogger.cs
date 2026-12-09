using Lace.Core.Debugging.Logging;
using System;

namespace Lace.Core.Abstractions.Debugging.Logging
{
    public interface IContextLogger<T>
    {
        void Log(
            LogLevel level,
            string message,
            bool debugOnly = false,
            Exception exception = null);

        void LogException(
            Exception exception,
            bool debugOnly = false);
    }
}

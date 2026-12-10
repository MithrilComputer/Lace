using Crestron.SimplSharp;
using Lace.Core.Abstractions.Debugging.Logging;
using Lace.Core.Debugging.Logging;

namespace Lace.Platform.Crestron.Logging
{
    public class CrestronLogger : ILogger
    {
        public void Log(LogLevel level, string message, bool debugOnly = false, Exception? exception = null)
        {
            #if !DEBUG
                if (debugOnly)
                    return;
            #endif

            CrestronConsole.PrintLine($"[{level}] {message}");

            if (exception != null)
            {
                CrestronConsole.PrintLine($"Exception: {exception.Message}");
                CrestronConsole.PrintLine($"Stack Trace: {exception.StackTrace}");
            }
        }

        public void LogException(Exception exception, bool debugOnly = false)
        {
            #if !DEBUG
                if (debugOnly)
                    return;
            #endif

            CrestronConsole.PrintLine($"Exception: {exception.Message}");
            CrestronConsole.PrintLine($"Stack Trace: {exception.StackTrace}");
        }
    }
}

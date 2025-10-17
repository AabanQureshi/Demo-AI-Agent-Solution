using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_AI_Agent.Utils
{
    using Microsoft.Extensions.Logging;
    using System;

    namespace Demo_AI_Agent.Infrastructure.Logging
    {
        public class CustomConsoleLogger : ILogger
        {
            private readonly string _categoryName;
            private readonly LogLevel _minimumLevel;

            public CustomConsoleLogger(string categoryName, LogLevel minimumLevel)
            {
                _categoryName = categoryName;
                _minimumLevel = minimumLevel;
            }

            public IDisposable BeginScope<TState>(TState state) => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel >= _minimumLevel;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                if (!IsEnabled(logLevel))
                    return;

                var originalColor = Console.ForegroundColor;
                try
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    var message = formatter(state, exception);
                    Console.WriteLine($"[{logLevel}] [{_categoryName}] {message}");
                    if (exception != null)
                        Console.WriteLine($"Exception: {exception.Message}\nStackTrace: {exception.StackTrace}");
                }
                finally
                {
                    Console.ForegroundColor = originalColor;
                }
            }
        }

        public class CustomConsoleLoggerProvider : ILoggerProvider
        {
            private readonly LogLevel _minimumLevel;

            public CustomConsoleLoggerProvider(LogLevel minimumLevel)
            {
                _minimumLevel = minimumLevel;
            }

            public ILogger CreateLogger(string categoryName)
            {
                return new CustomConsoleLogger(categoryName, _minimumLevel);
            }

            public void Dispose() { }
        }
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Belus.Logging
{
    public class MemoryLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly Func<MemoryLoggerOptions> _getCurrentConfig;
        private readonly List<LogEntry> _logEntries;
        private readonly System.Threading.Lock _locker = new();
        private long _nextLogEntryId = 1;

        public MemoryLogger(string categoryName) : this(categoryName, () => new MemoryLoggerOptions())
        {

        }

        public MemoryLogger(string categoryName, Func<MemoryLoggerOptions> getCurrentConfig)
        {
            _categoryName = categoryName;
            _getCurrentConfig = getCurrentConfig;
            _logEntries = new List<LogEntry>();
        }

        public IDisposable BeginScope<TState>(TState state) => default!;

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            if (formatter is null)
            {
                throw new ArgumentNullException(nameof(formatter));
            }

            MemoryLoggerOptions config = _getCurrentConfig();

            lock (_locker)
            {
                string message = $"{formatter(state, exception)}";
                _logEntries.Add(new LogEntry() { LogEntryId = _nextLogEntryId++, Date = DateTime.Now, Message = message, LogLevel = logLevel, CategoryName = _categoryName, Exception = exception });
            }
        }

        public IEnumerable<LogEntry> GetLogEntries()
        {
            return _logEntries;
        }
    }
}

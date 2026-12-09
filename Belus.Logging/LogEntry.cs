using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Belus.Logging
{
    public class LogEntry
    {
        public long LogEntryId { get; set; }
        public DateTime Date { get; set; }
        public LogLevel LogLevel { get; set; }
        public string Message { get; set; } = String.Empty;
        public string CategoryName { get; set; } = String.Empty;
        public Exception? Exception { get; set; }

        public override string ToString()
        {
            return $"{Date.ToString("yyyy-MM-dd HH:mm:ss")}\t[{LogLevel}] {Message}";
        }
    }
}

using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

//Ideas for improvements:
//https://andrewlock.net/creating-a-rolling-file-logging-provider-for-asp-net-core-2-0/
//https://github.com/nlog/NLog/wiki/File-target

namespace Belus.Logging
{
    [ProviderAlias("File")]
    public sealed class FileLoggerProvider : ILoggerProvider
    {
        private FileLoggerManager _fileLoggerManager;

        public FileLoggerProvider(FileLoggerManager fileLoggerManager)
        {
            _fileLoggerManager = fileLoggerManager ?? throw new ArgumentNullException(nameof(fileLoggerManager));
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new FileLogger(categoryName, _fileLoggerManager);
        }

        public void Dispose()
        {

        }
    }
}

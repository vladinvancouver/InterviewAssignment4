using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Belus.Logging
{
    [ProviderAlias("Memory")]
    public sealed class MemoryLoggerProvider : ILoggerProvider
    {
        private readonly IDisposable _onChangeToken;
        private MemoryLoggerOptions _currentConfig;

        public MemoryLoggerProvider(IOptionsMonitor<MemoryLoggerOptions> config)
        {
            _currentConfig = config.CurrentValue;
            _onChangeToken = config.OnChange(updatedConfig => _currentConfig = updatedConfig);
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new MemoryLogger(categoryName, GetCurrentConfig);
        }

        private MemoryLoggerOptions GetCurrentConfig()
        {
            return _currentConfig;
        }

        public void Dispose()
        {
            //_loggers.Clear();
            _onChangeToken.Dispose();
        }
    }
}

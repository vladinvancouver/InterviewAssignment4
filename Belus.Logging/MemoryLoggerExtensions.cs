using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Configuration;

namespace Belus.Logging
{
    public static class MemoryLoggerExtensions
    {
        public static ILoggingBuilder AddMemoryLogger(this ILoggingBuilder builder, Action<MemoryLoggerOptions> options)
        {
            builder.Services.AddSingleton<ILoggerProvider, MemoryLoggerProvider>();
            builder.Services.Configure(options);

            return builder;
        }
    }
}

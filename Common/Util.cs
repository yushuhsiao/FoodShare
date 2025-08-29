using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Common
{
    public static class SerilogExtensions
    {
        public const string DefaultPath = "logs";

        public static ILoggingBuilder InitSerilog(this WebApplicationBuilder builder)
        {
            builder.Logging.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger());
            return builder.Logging;
        }

    }
}

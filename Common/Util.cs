using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using Serilog;

namespace FoodShare
{
    public static class Util
    {
        public const string DateFormat = "yyyy-MM-dd";
        public const string TimeFormat = "yyyy-MM-dd HH:mm:ss.ffffff";
        public const string TimeFormat1 = "HH:mm:ss.ffffff";
        public const string TimeFormat2 = "yyyy-MM-dd HH:mm:ss";
        public const string TimeFormat3 = "HH:mm:ss";
    }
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

using FoodShare.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using StackExchange.Redis;
using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;

namespace FoodShare
{
    public static class WebApplicationInit
    {
        public const string DateFormat = "yyyy-MM-dd";
        public const string TimeFormat = "yyyy-MM-dd HH:mm:ss.ffffff";
        public const string TimeFormat1 = "HH:mm:ss.ffffff";
        public const string TimeFormat2 = "yyyy-MM-dd HH:mm:ss";
        public const string TimeFormat3 = "HH:mm:ss";

        //public static WebApplicationBuilder Init(string[] args)
        //{
        //    var builder = WebApplication.CreateBuilder(args);

        //    builder.InitSerilog().AddConsole();
        //    builder.Configuration.AddSqliteAppSettings();
        //    builder.Configuration.AddSqlServerAppSettings();

        //    builder.Services.AddRazorComponents()
        //        .AddInteractiveServerComponents()
        //        .Services.AddControllers(opts => opts.Filters.Add(new HttpStatusCodeFilter())).AddNewtonsoftJson().AddRandomId()
        //        .Services.AddRazorPages()
        //        .Services
        //        .AddHttpClient()
        //        .AddHttpContextAccessor()
        //        .AddConfigurationBinder()
        //        .AddViewLang()
        //        .AddRedisConnectionPool()
        //        .AddSingleton<DataService>()
        //        .AddSingleton<UserManager>()
        //        ;

        //    return builder;
        //}

        public static WebApplication WebApp { get; set; }

        public static WebApplication Init(this WebApplicationBuilder builder)
        {
            var app = WebApp = builder.Build();
            app.Services.GetService<DataService>();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            return app;
        }

        public static void LogError(this Microsoft.Extensions.Logging.ILogger logger, Exception ex)
        {
            logger = logger ?? WebApp?.Logger;
            if (logger == null)
                Console.WriteLine(ex.ToString());
            else
                logger.LogError(ex, ex.Message);
        }

        public static void OSX_Path()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                try
                {
                    var appsettings = Path.Combine(Environment.CurrentDirectory, "appsettings.json");
                    //Console.WriteLine($"{appsettings}, {File.Exists(appsettings)}");
                    if (!File.Exists(appsettings))
                    {
                        var p1 = new System.IO.FileInfo(Assembly.GetExecutingAssembly().Location).Directory;
                        if (p1.Parent?.Parent?.Name.IsEquals("bin") == true)
                            p1 = p1.Parent;
                        for (; p1 != null; p1 = p1.Parent)
                        {
                            var p2 = Path.Combine(p1.FullName, "appsettings.json");
                            //Console.WriteLine($"{p2}, {File.Exists(p2)}");
                            if (File.Exists(p2))
                            {
                                Environment.CurrentDirectory = p1.FullName;
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex) { WebApp.Logger.LogError(ex); }
                //if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || true)
                //{
                //    builder = WebApplication.CreateBuilder(new WebApplicationOptions
                //    {
                //        Args = args,
                //        ContentRootPath = AppContext.BaseDirectory,
                //        WebRootPath = "wwwroot"
                //    });
                //    ;
                //}
                //else
            }
        }

        public static IApplicationBuilder UseRequestError(this IApplicationBuilder app) => app.Use((context, next) =>
        {
            var result = next();
            var statusCode = (HttpStatusCode)context.Response.StatusCode;
            if (statusCode == HttpStatusCode.Unauthorized || statusCode == HttpStatusCode.NotFound)
                context.Response.Redirect($"/404?code={context.Response.StatusCode}&path={context.Request.Path}");
            return result;
        });

        public static ILoggingBuilder InitSerilog(this WebApplicationBuilder builder)
        {
            builder.Logging.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger());
            return builder.Logging;
        }
    }
}

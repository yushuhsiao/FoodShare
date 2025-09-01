using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Radzen;
using Serilog;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace FoodShare
{
    public static class Util
    {
        public const string DateFormat = "yyyy-MM-dd";
        public const string TimeFormat = "yyyy-MM-dd HH:mm:ss.ffffff";
        public const string TimeFormat1 = "HH:mm:ss.ffffff";
        public const string TimeFormat2 = "yyyy-MM-dd HH:mm:ss";
        public const string TimeFormat3 = "HH:mm:ss";

        public static WebApplicationBuilder Init(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
          
            builder.Logging.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger());

            builder.Configuration.AddSqliteAppSettings();

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .Services
                .AddHttpContextAccessor()
                .AddConfigurationBinder()
                .AddRadzenComponents()
                .AddBlazorBootstrap()
                .AddSingleton<DataService>()
                ;

            return builder;
        }

        public static WebApplication WebApp { get; private set; }

        public static WebApplication Init<App>(this WebApplicationBuilder builder)
        {
            var app = WebApp = builder.Build();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Services.GetService<DataService>();
            return app;
        }

        public static void AppError(Exception ex)
        {
            if (WebApp == null)
                Console.WriteLine(ex.ToString());
            else
                WebApp.Logger.LogError(ex, ex.Message);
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
                catch (Exception ex) { Util.AppError(ex); }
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
    }
}

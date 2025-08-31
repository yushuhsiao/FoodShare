using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace FoodShare
{
    public class Program
    {
        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<AvaloniaApp>()
                .UsePlatformDetect() 
                .With(new X11PlatformOptions
                {
                    EnableMultiTouch = true,
                    UseDBusMenu = true,
                    EnableIme = true
                })
                .LogToTrace()  
                .UseDesktopWebView();

        
        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                WebApplicationBuilder builder;
                if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    builder = WebApplication.CreateBuilder(new WebApplicationOptions
                    {
                        Args = args,
                        ContentRootPath = AppContext.BaseDirectory,
                        WebRootPath = "wwwroot"
                    });
                }
                else
                {
                    builder = WebApplication.CreateBuilder(args);
                }

                builder.Init().Services.AddSingleton<MainWindow>();

                var app = builder.Init<App>();

                app.RunAsync();

                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            }
            catch (Exception ex)
            {
                Util.WebApp?.Logger.LogError(ex, ex.Message);
            }
        }
    }
}

using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using Microsoft.Extensions.DependencyInjection;
using System;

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
                Util.OSX_Path();

                var builder = Util.Init(args);

                builder.Services.AddSingleton<MainWindow>();

                var app = builder.Init<App>();
                app.RunAsync();
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
                //app.Run();
            }
            catch (Exception ex) { Util.AppError(ex); }
        }
    }
}

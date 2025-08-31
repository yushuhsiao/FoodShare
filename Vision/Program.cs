using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace FoodShare
{
    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                var builder = Util.Init(args);

                builder.Services.AddSingleton<MainWindow>();

                var app = builder.Init<App>();

                app.RunAsync();

                AppBuilder.Configure(app.Services.CreateInstance<AvaloniaApp>)
                  .UsePlatformDetect() 
                  .LogToTrace()
                  .UseDesktopWebView()
                  .StartWithClassicDesktopLifetime(args)
                  ;
            }
            catch (Exception ex)
            {
                Util.WebApp?.Logger.LogError(ex, ex.Message);
            }
        }
    }
}

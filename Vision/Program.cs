using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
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
                WebApplicationInit.OSX_Path();

                var builder = WebApplicationInit.Init(args);
                builder.Services
                    .AddCookieAuth<Services.MemoryTicketStore>()
                    .AddSingleton<MainWindow>()
                ;

                var app = builder.Init();
                //app.UseHttpsRedirection();
                app.UseRequestError();
                app.UseAntiforgery();
                app.UseAuth();
                app.MapControllers();
                //app.MapRazorPages();
                app.MapStaticAssets();
                app.MapRazorComponents<App>()
                    .AddInteractiveServerRenderMode();
                app.RunAsync();
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            }
            catch (Exception ex) { WebApplicationInit.WebApp.Logger.LogError(ex); }
        }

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
    }
}

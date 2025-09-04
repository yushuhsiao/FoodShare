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
        public const string Title = "Member";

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
                    .AddSingleton<Services.CameraService>()
                ;

                var app = builder.Init();
                //app.UseHttpsRedirection();
                app.UseRequestError();
                app.UseAntiforgery();
                app.UseWebSockets();
                app.MapGet(Services.CameraService.url, context => context.RequestServices.GetService<Services.CameraService>().AcceptAsync(context));
                app.UseAuth();
                app.MapControllers();
                //app.MapRazorPages();
                app.MapStaticAssets();
                app.MapRazorComponents<App>()
                    .AddInteractiveServerRenderMode();
                app.RunAsync();
                AppBuilder.Configure<AvaloniaApp>()
                    .UsePlatformDetect()
                    .With(new X11PlatformOptions { EnableMultiTouch = true, UseDBusMenu = true, EnableIme = true })
                    .LogToTrace()
                    .UseDesktopWebView()
                    .StartWithClassicDesktopLifetime(args);
            }
            catch (Exception ex) { WebApplicationInit.WebApp.Logger.LogError(ex); }
        }
    }
}

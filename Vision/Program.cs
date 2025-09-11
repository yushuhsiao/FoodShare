using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using System;
using System.ComponentModel;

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
                    .AddRadzenComponents()
                    .AddBlazorBootstrap()
                    .AddCookieAuth<Services.MemoryTicketStore>()
                    .AddSingleton<MainWindow>()
                    .AddSingleton<Services.CameraService>()
                ;

                var app = builder.Init();
                var camera = app.Services.GetService<Services.CameraService>();
                app.UseHttpsRedirection();
                app.UseRequestError();
                app.UseAntiforgery();
                app.UseWebSockets();
                //app.MapGet(camera.url, context => context.RequestServices.GetService<Services.CameraService>().AcceptAsync(context));
                app.MapGet($"/{camera.url}", camera.MapGet);
                app.UseAuth();
                app.UseViewLang();
                app.MapControllers();
                //app.MapRazorPages();
                app.MapStaticAssets();
                app.MapRazorComponents<App>()
                    .AddInteractiveServerRenderMode();
                var gui = !app.Configuration.GetValue<bool>("Avalonia_Hide");
                if (gui)
                {
                    app.RunAsync();
                    AppBuilder.Configure<AvaloniaApp>()
                        .UsePlatformDetect()
                        .With(new X11PlatformOptions { EnableMultiTouch = true, UseDBusMenu = true, EnableIme = true })
                        .LogToTrace()
                        .UseDesktopWebView()
                        .StartWithClassicDesktopLifetime(args);
                }
                else
                    app.Run();
            }
            catch (Exception ex) { WebApplicationInit.WebApp.Logger.LogError(ex); }
        }
    }
}

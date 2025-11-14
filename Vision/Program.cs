using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using FoodShare.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Radzen;
using System;
using System.ComponentModel;
using StackExchange.Redis;
using FoodShare.Components.Pages;

namespace FoodShare
{
    public class Program
    {
        public const string Title = "Vision";

        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                WebApplicationInit.OSX_Path();

                var builder = WebApplication.CreateBuilder(args);

                builder.InitSerilog().AddConsole();
                builder.Configuration.AddSqliteAppSettings();
                builder.Configuration.AddSqlServerAppSettings();

                builder.Services.AddRazorComponents()
                    .AddInteractiveServerComponents()
                    .AddInteractiveWebAssemblyComponents()
                    .Services.AddControllers(opts => opts.Filters.Add(new HttpStatusCodeFilter())).AddNewtonsoftJson().AddRandomId()
                    .Services.AddRazorPages()
                    .Services
                    .AddHttpClient()
                    .AddHttpContextAccessor()
                    .AddConfigurationBinder()
                    .AddViewLang()
                    .AddRedisConnectionPool()
                    .AddRadzenComponents()
                    .AddBlazorBootstrap()
                    .AddSingleton<DataService>()
                    .AddSingleton<UserManager>()
                    .AddCookieAuth<Services.MemoryTicketStore>()
                    .AddSingleton<MainWindow>()
                    .AddSingleton<Services.BarcodeService>()
                ;

                var app = builder.Init();
                var camera = app.Services.GetService<Services.BarcodeService>();
                app.UseHttpsRedirection();
                //app.UseRequestError();
                app.UseStatusCodePagesWithReExecute("/404", createScopeForStatusCodePages: true);
                app.UseAntiforgery();
                app.UseWebSockets();
                app.MapGet($"/{camera.url}", camera.MapGet);
                app.UseAuth();
                app.UseViewLang();
                app.MapControllers();
                //app.MapRazorPages();
                app.MapStaticAssets();
                app.MapRazorComponents<App>()
                    .AddInteractiveServerRenderMode()
                    .AddInteractiveWebAssemblyRenderMode()
                    .AddAdditionalAssemblies(typeof(VisionWebAssembly).Assembly);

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

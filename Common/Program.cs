using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Radzen;
using System;
using FoodShare.Components;
#if VISION
using _STAThreadAttribute = System.STAThreadAttribute;
#else
class _STAThreadAttribute : Attribute { }
#endif

namespace FoodShare
{
    public class Program
    {
        private static WebApplication App;

        [_STAThread]
        public static void Main(string[] args)
        {
            frmMain.Initialize();
            var builder = WebApplication.CreateBuilder(args);
            try
            {
                builder.InitSerilog().AddConsole();
                builder.Configuration.AddSqliteAppSettings();

                // Add services to the container.
                builder.Services.AddRazorComponents()
                    .AddInteractiveServerComponents()
                    .Services
                    .AddHttpContextAccessor()
                    .AddConfigurationBinder()
                    .AddRadzenComponents()
                    .AddBlazorBootstrap()
                    .AddSingleton<DataService>()
                    .AddSingleton<frmMain>()
                    ;

                var app = App = builder.Build();

                // Configure the HTTP request pipeline.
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

                app.RunAsync();
                app.Services.GetService<DataService>();
                app.Services.GetService<frmMain>().Run(app);
            }
            catch (Exception ex)
            {
                App?.Logger.LogError(ex, ex.Message);
            }
        }

#if !VISION
        private class frmMain
        {
            public static void Initialize() { }
            public void Run(WebApplication app) => app.WaitForShutdown();
        }
#endif
    }
}

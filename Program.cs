using Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Radzen;
using Yushu.Components;

namespace Yushu
{
    public class Program
    {
#if VISION
        [System.STAThread]
#endif
        public static void Main(string[] args)
        {
#if VISION
            ApplicationConfiguration.Initialize();
#endif
            var builder = WebApplication.CreateBuilder(args);
            builder.InitSerilog().AddConsole();

            // Add services to the container.
#if VISION
            builder.Configuration.AddSqliteAppSettings();
            builder.Services.AddSingleton<frmMain>();
#endif

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .Services
                .AddHttpContextAccessor()
                .AddConfigurationBinder()
                .AddRadzenComponents()
                .AddBlazorBootstrap()
                ;

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

#if VISION
            app.RunAsync();
            System.Windows.Forms.Application.Run(app.Services.GetService<frmMain>());
#else
            app.Run();
#endif
        }
    }
}

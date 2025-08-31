using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Radzen;
using Serilog;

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
    }
}

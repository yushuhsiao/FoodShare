using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Radzen;
using StackExchange.Redis;
using System;

namespace FoodShare
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {

                var builder = WebApplication.CreateBuilder(args);

                builder.InitSerilog().AddConsole();
                builder.Configuration.AddSqliteAppSettings();
                //builder.Configuration.AddSqlServerAppSettings();

                // Add services to the container.
                builder.Services.AddRazorComponents()
                    .AddInteractiveServerComponents()

                    .Services.AddControllers(opts => opts.Filters.Add(new Services.HttpStatusCodeFilter())).AddNewtonsoftJson().AddRandomId()
                    //.Services.AddRazorPages()
                    .Services
                    .AddHttpClient()
                    .AddHttpContextAccessor()
                    .AddConfigurationBinder()
                    .AddViewLang()
                    .AddRedisConnectionPool()
                    .AddRadzenComponents()
                    .AddBlazorBootstrap()
                    .AddSingleton<DataService>()
                    .AddSingleton<Services.UserManager>()
                    .AddCookieAuth<Services.RedisTicketStore>()
                    ;

                var app = builder.Init();

                app.UseStatusCodePagesWithReExecute("/404", createScopeForStatusCodePages: true);
                app.UseHttpsRedirection();
                app.UseAntiforgery();
                app.UseAuth();
                app.UseViewLang();
                app.MapControllers();
                //app.MapRazorPages();
                app.MapStaticAssets();
                app.MapRazorComponents<App>()
                    .AddInteractiveServerRenderMode();
                app.Run();
            }
            catch (Exception ex) { WebApplicationInit.WebApp?.Logger.LogError(ex); }
        }
    }
}

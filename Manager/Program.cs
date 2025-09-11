using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using System;

namespace FoodShare
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var builder = WebApplicationInit.Init(args);
                builder.Services
                    .AddCookieAuth<Services.RedisTicketStore>()
                    .AddRadzenComponents()
                    .AddBlazorBootstrap()
                    ;
                var app = builder.Init();
                //app.UseHttpsRedirection();
                app.UseRequestError();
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
            catch (Exception ex) { WebApplicationInit.WebApp.Logger.LogError(ex); }
        }
    }
}

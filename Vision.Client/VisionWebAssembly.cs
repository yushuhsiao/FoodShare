using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace FoodShare
{
    public class VisionWebAssembly
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            builder.Services
                .AddScoped<Radzen.DialogService>()
                .AddScoped<Radzen.NotificationService>()
                .AddScoped<Radzen.TooltipService>()
                .AddScoped<Radzen.ContextMenuService>()
                .AddScoped<Radzen.ThemeService>()
                ;

            await builder.Build().RunAsync();
        }
    }
}

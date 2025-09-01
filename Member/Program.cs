using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace FoodShare
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var builder = Util.Init(args);

                builder.Services
                    .AddRazorPages()
                    ;

                var app = builder.Init<App>();
                app.MapRazorPages();
                app.Run();
            }
            catch (Exception ex) { Util.AppError(ex); }
        }
    }
}

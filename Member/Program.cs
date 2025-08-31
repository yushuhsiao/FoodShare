using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using System;

namespace FoodShare
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args).Init();

                var app = builder.Init<App>();

                app.Run();
            }
            catch (Exception ex)
            {
                Util.WebApp?.Logger.LogError(ex, ex.Message);
            }
        }
    }
}

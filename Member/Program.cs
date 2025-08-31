using FoodShare.Components;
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
                var builder = Util.Init(args);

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

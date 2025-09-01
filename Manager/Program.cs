using FoodShare.Components;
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
            catch (Exception ex) { Util.AppError(ex); }
        }
    }
}

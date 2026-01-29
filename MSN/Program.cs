using MSN.Components;
using System.Xml;

namespace MSN
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            var dir = Path.Combine(app.Environment.ContentRootPath, "msn");

            var xml = Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories);

            for(var i=0; i< xml.Length; i++)
            {
                string file = xml[i];
                try
                {
                    var doc = new XmlDocument();
                    doc.LoadXml(File.ReadAllText(file));
                }
                catch
                {
                    ;
                }
            }

            app.Run();
        }

    }
}

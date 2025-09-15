using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Net;
using System.Security.Principal;
using System.Threading.Tasks;

namespace FoodShare
{
    public static class AuthExtensions
    {
        public static bool IsLogin(this IHttpContextAccessor httpContext) => httpContext?.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        public static bool IsLogin(this HttpContext httpContext) => httpContext?.User?.Identity?.IsAuthenticated ?? false;

        public static IServiceCollection AddCookieAuth<TicketStore>(this IServiceCollection services, string scheme = null)
            where TicketStore : ITicketStore
        {
            scheme = scheme ?? typeof(AuthExtensions).Namespace;
            // add cookie policy
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = Microsoft.AspNetCore.Http.SameSiteMode.None;
            });

            var _authBuilder = services
                .AddAuthentication(options =>
                {
                    // add cookie authentication (for user)
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    //options.RequireAuthenticatedSignIn = true;
                })
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    //var services = Interlocked.CompareExchange(ref _services, null, null);
                    options.Cookie.Name = scheme;
                    //options.SessionStore = services.GetService<ITicketStore>();
                    //options.Events = new _CookieAuthenticationEvents();
                    options.Events.OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        return Task.CompletedTask;
                    };
                });

            services.AddSingleton<ITicketStore>(services => services.CreateInstance<TicketStore>());
            services.AddTransient<IPrincipal>(service => service.GetService<IHttpContextAccessor>()?.HttpContext?.User);
            return services;
        }

        private class CookiePostConfigure : IPostConfigureOptions<CookieAuthenticationOptions>
        {
            private IServiceProvider _service;

            public CookiePostConfigure(IServiceProvider service)
            {
                _service = service;
            }

            public void PostConfigure(string name, CookieAuthenticationOptions options)
            {
                options.SessionStore = _service.GetService<ITicketStore>();
            }
        }

        //static IServiceProvider _services;

        public static IApplicationBuilder UseAuth(this IApplicationBuilder app)
        {
            //Interlocked.Exchange(ref _services, app.ApplicationServices);
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();
            return app;
        }
    }
}

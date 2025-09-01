using FoodShare.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace FoodShare.Controllers
{
    public class AuthController : Controller
    {
        [AllowAnonymous]
        [HttpPost("/Login")]
        public async Task<LoginResponse> Login([FromBody] LoginRequest modal)
        {
            try
            {
                if (modal == null)
                {
                    await HttpContext.SignOutAsync();
                    return new LoginResponse { Success = true };
                }

                if (!string.IsNullOrEmpty(modal.SessionId))
                {
                    var ticketStore = HttpContext.RequestServices.GetService<ITicketStore>();
                    var ticket = await ticketStore.RetrieveAsync(modal.SessionId);
                    if (ticket != null)
                    {
                        await HttpContext.SignInAsync(ticket.Principal);
                        return new LoginResponse { Success = true };
                    }
                }
            }
            catch (Exception ex)
            {
                HttpContext.RequestServices.GetService<ILogger<AuthController>>().LogError(ex, ex.Message);
            }
            return new LoginResponse { Success = false };
        }
    }
}

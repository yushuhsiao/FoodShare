using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FoodShare.Services
{
    public class MemoryTicketStore : ITicketStore
    {
        private Dictionary<string, AuthenticationTicket> _data = new Dictionary<string, AuthenticationTicket>();

        async Task ITicketStore.RemoveAsync(string key)
        {
            lock (_data)
                while (_data.ContainsKey(key))
                    _data.Remove(key);
            await Task.CompletedTask;
        }

        async Task ITicketStore.RenewAsync(string key, AuthenticationTicket ticket)
        {
            lock (_data)
                _data[key] = ticket;
            await Task.CompletedTask;
        }

        async Task<AuthenticationTicket> ITicketStore.RetrieveAsync(string key)
        {
            AuthenticationTicket ticket;
            lock (_data)
                _data.TryGetValue(key, out ticket);
            return await Task.FromResult(ticket);
        }

        async Task<string> ITicketStore.StoreAsync(AuthenticationTicket ticket)
        {
            if (ticket.Principal.GetSessionId(out var sessionId) == false)
            {
                sessionId = Guid.NewGuid().ToString();
                ticket.Principal.SetSessionId(sessionId);
                lock (_data)
                    _data[sessionId] = ticket;
            }
            return await Task.FromResult(sessionId);
        }
    }
}

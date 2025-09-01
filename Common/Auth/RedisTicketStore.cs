using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace FoodShare.Services
{
    public class RedisTicketStore : ITicketStore
    {
        private IServiceProvider _service;
        private ILogger _logger;
        private IConfiguration _config;

        public RedisTicketStore(IServiceProvider service)
        {
            _service = service;
            _logger = service.GetService<ILogger<RedisTicketStore>>();
            _config = service.GetService<IConfiguration<RedisTicketStore>>();
        }

        private string MakeKey(string sessionId) => $"User:{sessionId}";

        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings, Key = "RedisTicketStore")]
        public string Redis => _config.GetValue<string>();

        public async Task RemoveAsync(string key)
        {
            try
            {
                using (var redis = await _service.GetRedisConnectionAsync(Redis))
                    await redis.KeyDeleteAsync(MakeKey(key));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public async Task RenewAsync(string key, AuthenticationTicket ticket)
        {
            try
            {
                var obj = new RedisTicketStoreItem
                {
                    UserId = ticket.Principal.GetUserId(),
                    Ticket = TicketSerializer.Default.Serialize(ticket)
                };

                var t1 = ticket.Properties.IssuedUtc ?? DateTimeOffset.Now;
                var t2 = ticket.Properties.ExpiresUtc ?? DateTimeOffset.Now.AddDays(1);
                var t3 = t2 - t1;

                using (var redis = await _service.GetRedisConnectionAsync(Redis))
                    await redis.SetObjectAsync(MakeKey(key), obj, expiry: t3);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public async Task<AuthenticationTicket> RetrieveAsync(string key)
        {
            try
            {
                using (var redis = await _service.GetRedisConnectionAsync(Redis))
                {
                    var obj = await redis.GetObjectAsync<RedisTicketStoreItem>(MakeKey(key));
                    if (obj == null)
                        return null;
                    var ticket = TicketSerializer.Default.Deserialize(obj.Ticket);
                    return ticket;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return null;
            }
        }

        public async Task<string> StoreAsync(AuthenticationTicket ticket)
        {
            try
            {
                if (ticket.Principal.GetSessionId(out var sessionId) == false)
                {
                    sessionId = Guid.NewGuid().ToString();
                    ticket.Principal.SetSessionId(sessionId);
                }
                await this.RenewAsync(sessionId, ticket);

                return sessionId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return null;
            }
        }

        private class RedisTicketStoreItem
        {
            public int? UserId { get; set; }
            public byte[] Ticket { get; set; }
        }
    }
}
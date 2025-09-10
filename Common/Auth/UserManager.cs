using Dapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FoodShare.Services
{
    public class UserManager
    {
        public const string Role_Admin = "Admin";
        public const string Role_User = "User";

        private IServiceProvider _service;
        private DataService _dataService;

        public UserManager(IServiceProvider service)
        {
            _service = service;
            _dataService = service.GetService<DataService>();
        }

        public async Task<(bool, string)> DoLogin(NavigationManager nav, string username, string password, IJSRuntime js)
        {
            // 使用者登入帳號密碼驗證會在 Blazor Action 執行, 但無法儲存 cookie 內容
            // 所以驗證通過之後需要呼叫 api 設定 cookie
            try
            {
                var user = await this.GetUser(username, true);
                if (user != null)
                {
                    if (await this.VerifyPassword(user, password))
                    {
                        // store identity
                        var ticketStore = _service.GetService<ITicketStore>();
                        var principal = new ClaimsPrincipal(new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme))
                            .SetUserId(user.Id)
                            .SetUserName(user.UserName);
                        foreach (var role in user.Roles)
                            principal.AddRole(role);
                        var sessionId = await ticketStore.StoreAsync(new AuthenticationTicket(principal, CookieAuthenticationDefaults.AuthenticationScheme));

                        // 呼叫 api 設定 cookie
                        var apiResult = await js.InvokeAsync<Models.LoginResponse>("Login", "/Login", new { SessionId = sessionId });
                        if (apiResult.Success)
                        {
                            // 強制頁面重新載入
                            nav.NavigateTo(nav.Uri, true);
                            return (true, sessionId);
                        }
                        else
                        {
                            return (false, "Unknown error !");
                        }
                    }
                    else return (false, "Password error !");
                }
                else return (false, "User not exist !");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task DoLogout(NavigationManager nav, IJSRuntime js)
        {
            try
            {
                var r = await js.InvokeAsync<Models.LoginResponse>("Login", "/Login", null);
                if (r.Success)
                    nav.NavigateTo("/", true);
                //nav.Refresh(true);
                //nav.NavigateTo(nav.Uri, true);
            }
            catch { }
        }

        public async Task CreateUser(Entity.Users data)
        {
            using (var db = _dataService.OpenCoreDb())
                await CreateUser(db, data);
        }

        public string EncryptPassword(string username, string password)
        {
            var data1 = Crypto.TripleDES.Encrypt(password, password, username, Encoding.UTF8);
            var data2 = Crypto.SHA512(data1);
            return Convert.ToBase64String(data2);
        }

        private async Task CreateUser(IDbConnection db, Entity.Users data)
        {
            using (var tran = db.BeginTransaction())
            {
                try
                {
                    var result = await tran.QueryFirstAsync<Entity.Users>($@"
insert into {TableName<Entity.Users>.Value} (UserName, Password)
values (@UserName, @Password) ;
select * from {TableName<Entity.Users>.Value} where UserName = @UserName ;  ", new
                    {
                        UserName = data.UserName,
                        Password = EncryptPassword(data.UserName, data.Password)
                    });
                    IEnumerable<string> roles = data.Roles;
                    roles = roles ?? Array.Empty<string>();
                    foreach (var role in roles)
                    {
                        await tran.ExecuteAsync($@"
insert into {TableName<Entity.UserRole>.Value} (UserId, Role)
values (@UserId, @Role)", new { UserId = result.Id, Role = role });
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                }
            }
        }

        public async Task<Entity.Users> GetUser(string username, bool getRoles = false)
        {
            username = username.ToLower();
            for (int i = 0; ; i++)
            {
                using (var db = _dataService.OpenCoreDb())
                {
                    var user = await db.QueryFirstOrDefaultAsync<Entity.Users>($@"
select * from  {TableName<Entity.Users>.Value} where UserName = @UserName ;  ", new { UserName = username });
                    if (user == null)
                    {
                        // create default user
                        if (i == 0 && string.Equals(username, Entity.Users.DefaultUserName, StringComparison.OrdinalIgnoreCase))
                        {
                            user = new Entity.Users
                            {
                                UserName = Entity.Users.DefaultUserName,
                                Password = Entity.Users.DefaultPassword,
                                Roles = new List<string>() { Role_Admin, Role_User }
                            };
                            await CreateUser(db, user);
                            continue;
                        }
                    }
                    else if (getRoles)
                    {
                        var roles = await db.QueryAsync<Entity.UserRole>($" select * from {TableName<Entity.UserRole>.Value} where UserId=@Id ;", user);
                        user.Roles = roles.Select(x => x.Role).ToList();
                    }
                    return user;
                }
            }
        }

        public async Task<Entity.Users> GetUser(int userId, bool getRoles = false)
        {
            using (var db = _dataService.OpenCoreDb())
            {
                var user = await db.QueryFirstOrDefaultAsync<Entity.Users>($@"
select * from  {TableName<Entity.Users>.Value} where Id = @Id ;  ", new { Id = userId });
                if (user == null)
                    return null;

                if (getRoles)
                {
                    var roles = await db.QueryAsync<Entity.UserRole>($" select * from {TableName<Entity.UserRole>.Value} where UserId=@Id ;", user);
                    user.Roles = roles.Select(x => x.Role).ToList();
                }
                return user;
            }
        }

        public async Task<bool> VerifyPassword(int userId, string password) => await VerifyPassword(await this.GetUser(userId), password);

        public async Task<bool> VerifyPassword(Entity.Users userData, string password)
        {
            if (userData != null)
            {
                var p = this.EncryptPassword(userData.UserName, password);
                return userData.Password == p;
            }
            return await Task.FromResult(false);
        }

        public async Task<bool> SetPassword(int userId, string password) => await SetPassword(await this.GetUser(userId), password);

        public async Task<bool> SetPassword(Entity.Users userData, string password)
        {
            if (userData != null)
            {
                userData.Password = this.EncryptPassword(userData.UserName, password);
                using (var db = _dataService.OpenCoreDb())
                {
                    db.Execute($@"
update {TableName<Entity.Users>.Value} set Password = @Password where Id = @Id", userData);
                    return await Task.FromResult(true);
                }
            }
            return await Task.FromResult(false);
        }
    }
}
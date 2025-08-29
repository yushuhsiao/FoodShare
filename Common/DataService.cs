using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;

namespace FoodShare
{
    public partial class DataService : IServiceProvider
    {
        public IServiceProvider Service { get; }
        private IConfiguration _config;
        private ILogger _logger;
        private IWebHostEnvironment _env;

        public DataService(IServiceProvider service)
        {
            Service = service;
            _config = service.GetService<IConfiguration<DataService>>();
            _logger = service.GetService<ILogger<DataService>>();
            _env = service.GetService<IWebHostEnvironment>();
            //using (var db = OpenMainDb())
            //{
            //    var t = db.ExecuteScalar<DateTime>("select getdate();");
            //    ;
            //}
        }

        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings, Key = "MainDb")]
        public string MainDb
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }
        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings, Key = "LogDb")]
        public string LogDb
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }
        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings, Key = "RedisConfig")]
        public string Redis
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }

        public IDbConnection /*        */ OpenMainDb /*      */ () => this.OpenDb(MainDb);
        public Task<IDbConnection> /*  */ OpenMainDbAsync /* */ () => this.OpenDbAsync(MainDb);
        public IDbConnection /*        */ OpenLogDb /*       */ () => this.OpenDb(LogDb);
        public Task<IDbConnection> /*  */ OpenLogDbAsync /*  */ () => this.OpenDbAsync(LogDb);
        public RedisConnection /*      */ OpenRedis /*       */ () => Service.GetRedisConnection(Redis);
        public Task<RedisConnection> /**/ OpenRedisAsync /*  */ () => Service.GetRedisConnectionAsync(Redis);

        private IDbConnection OpenDb(string connectionString)
        {
            var db = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
            db.Open();
            return db;
        }

        private async Task<IDbConnection> OpenDbAsync(string connectionString)
        {
            var db = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
            await db.OpenAsync();
            return db;
        }

        [DebuggerStepThrough]
        object IServiceProvider.GetService(Type serviceType) => Service.GetService(serviceType);
    }
}

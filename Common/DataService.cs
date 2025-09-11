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
    public partial class DataService
    {
        private IServiceProvider _service;
        private IConfiguration _config;
        private ILogger _logger;
        private IWebHostEnvironment _env;

        public DataService(IServiceProvider service)
        {
            _service = service;
            _config = service.GetService<IConfiguration<DataService>>();
            _logger = service.GetService<ILogger<DataService>>();
            _env = service.GetService<IWebHostEnvironment>();
            SqlMapper.AddTypeHandler(DateTimeHandler.Instance);
            Task.Run(async () =>
            {
                try
                {
                    using (var db = await OpenCoreDbAsync())
                    {
                        var t = db.ExecuteScalar<DateTime>("select getdate();");
                        t = DateTime.SpecifyKind(t, DateTimeKind.Utc).ToLocalTime();
                        ;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            });
        }

        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings)]
        //[AppSettingProvider(typeof(SqliteAppSettingsConfigurationProvider), Enablewrite = true)]
        //[AppSettingProvider(typeof(SqlServerAppSettingsConfigurationProvider))]
        public string CoreDb
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }
        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings)]
        public string UserDb
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }
        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings)]
        public string LogDb
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }
        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings)]
        public string RedisConfig
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }
        [AppSetting(SectionName = AppSettingAttribute.ConnectionStrings)]
        public string RedisTicketStore
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }

        public IDbConnection /*        */ OpenCoreDb /*               */ () => this.OpenDb(CoreDb);
        public Task<IDbConnection> /*  */ OpenCoreDbAsync /*          */ () => this.OpenDbAsync(CoreDb);
        public IDbConnection /*        */ OpenUserDb /*               */ () => this.OpenDb(UserDb);
        public Task<IDbConnection> /*  */ OpenUserDbAsync /*          */ () => this.OpenDbAsync(UserDb);
        public IDbConnection /*        */ OpenLogDb /*                */ () => this.OpenDb(LogDb);
        public Task<IDbConnection> /*  */ OpenLogDbAsync /*           */ () => this.OpenDbAsync(LogDb);
        public RedisConnection /*      */ OpenRedisConfig /*          */ () => this.GetRedisConnection(RedisConfig);
        public Task<RedisConnection> /**/ OpenRedisConfigAsync /*     */ () => this.GetRedisConnectionAsync(RedisConfig);
        public RedisConnection /*      */ OpenRedisTicketStore /*     */ () => this.GetRedisConnection(RedisTicketStore);
        public Task<RedisConnection> /**/ OpenRedisTicketStoreAsync /**/ () => this.GetRedisConnectionAsync(RedisTicketStore);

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

    }

    partial class DataService : IServiceProvider
    {
        [DebuggerStepThrough]
        object IServiceProvider.GetService(Type serviceType) => _service.GetService(serviceType);

        // 資料庫取得的時間一律轉換為本地時間
        private class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
        {
            public static readonly DateTimeHandler Instance = new DateTimeHandler();

            public override DateTime Parse(object value)
            {
                //var httpContext = _service.GetService<IHttpContextAccessor>();
                //var cul = _service.GetService<RequestCulture>();
                if (value is DateTime t)
                {
                    return t.Kind switch
                    {
                        DateTimeKind.Unspecified => DateTime.SpecifyKind(t, DateTimeKind.Utc).ToLocalTime(),
                        DateTimeKind.Utc => t.ToLocalTime(),
                        _ => t
                    };
                }
                return DateTime.MinValue;
            }

            public override void SetValue(IDbDataParameter parameter, DateTime value)
            {
                parameter.Value = value.Kind switch
                {
                    DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime(),
                    DateTimeKind.Local => value.ToUniversalTime(),
                    _ => value
                };
            }
        }
    }

    partial class DataService
    {
        public async Task<ConfigRow> UpdateRow(ConfigRow row, ConfigRow old = null)
        {
            if (row == null) return row;
            using (var db = await this.OpenCoreDbAsync())
            using (var tran = db.BeginTransaction())
            {
                ConfigRow r;
                if (old == null)
                {
                    r = await tran.QueryFirstAsync<ConfigRow>($@"
INSERT INTO {TableName<ConfigRow>.Value}
       ( Key1, Key2, Index1, Index2, Value, Description)
VALUES (@Key1,@Key2,@Index1,@Index2,@Value,@Description);
SELECT * FROM {TableName<ConfigRow>.Value} WHERE Id = SCOPE_IDENTITY();", row);
                }
                else
                {
                    r = await tran.QueryFirstAsync<ConfigRow>($@"UPDATE {TableName<ConfigRow>.Value} SET
    Key1 = @Key1, Index1 = @Index1,
    Key2 = @Key2, Index2 = @Index2,
    Value = @Value, Description = @Description
WHERE Id = @Id;
SELECT * FROM {TableName<ConfigRow>.Value}
WHERE Id = @Id;", row);
                }
                tran.Commit();
                await UpdateConfigVersion();
                return r;
            }
        }

        public async Task DeleteRow(ConfigRow row)
        {
            using (var db = await this.OpenCoreDbAsync())
            using (var tran = db.BeginTransaction())
            {
                tran.Execute($"DELETE FROM {TableName<ConfigRow>.Value} WHERE Id=@Id", row);
                tran.Commit();
            }
            await UpdateConfigVersion();
        }

        public async Task UpdateConfigVersion()
        {
            using (var redis = await OpenRedisConfigAsync())
                await redis.KeyDeleteAsync(SqlServerAppSettingsConfigurationProvider.REDISKEY_CONFIG);
        }
    }
}

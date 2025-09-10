using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class ServiceExtensions
    {
        public static IConfigurationBuilder AddSqlServerAppSettings(this IConfigurationBuilder builder)
        {
            builder.Add(new SqlServerAppSettingsConfigurationSource());
            return builder;
        }
    }
}

namespace Microsoft.Extensions.Configuration
{
    public class SqlServerAppSettingsConfigurationSource : IConfigurationSource
    {
        IConfigurationProvider IConfigurationSource.Build(IConfigurationBuilder builder)
            => new SqlServerAppSettingsConfigurationProvider();
    }

    public class SqlServerAppSettingsConfigurationProvider : AppSettingBinder.Provider
    {
        private Interlocked<IServiceProvider> _service = new Interlocked<IServiceProvider>();

        public override void OnInit(IServiceProvider service) => _service.Value = service;

        public const string REDISKEY_CONFIG = "Config";

        private void ReadData(FoodShare.DataService dataService)
        {
            using (var redis = dataService.OpenRedisConfig())
            {
                var rows1 = redis.GetObject<FoodShare.ConfigRow[]>(REDISKEY_CONFIG);
                if (Import(rows1)) return;
                using (var db = dataService.OpenCoreDb())
                {
                    var rows2 = db.Query<FoodShare.ConfigRow>($"SELECT * FROM {TableName<FoodShare.ConfigRow>.Value}");
                    Import(rows2);
                    var timeout = TimeSpan.FromMinutes(30);
                    redis.StringSet(REDISKEY_CONFIG, "", timeout);
                    _ = Task.Run(async () => await redis.SetObjectAsync(REDISKEY_CONFIG, rows2, timeout));
                }
            }
        }
        private bool Import(IEnumerable<FoodShare.ConfigRow> rows)
        {
            if (rows == null) return false;
            Data.Clear();
            foreach (var row in rows)
                Data[AppSettingBinder.BuildKey(row.Key1, row.Key2, row.Index1, row.Index1)] = row.Value;
            if (Data.Count == 0)
                Data[""] = "";
            return true;
        }

        private Interlocked<string> _tryGet = new Interlocked<string>();
        private Stopwatch redis_timer = new Stopwatch(); // 檢查 redis 的間格時間

        public override bool TryGet(string key, out string value)
        {
            if (_tryGet.TrySet(key))
            {
                try
                {
                    if (_service.GetValue(out var service))
                    {
                        var dataService = service.GetService<FoodShare.DataService>();
                        if (Data.Count == 0)
                            ReadData(dataService);
                        else if (redis_timer.IsRunning == false || redis_timer.ElapsedMilliseconds > 3000)
                        {
                            redis_timer.Restart();
                            using (var redis = dataService.OpenRedisConfig())
                                if (redis.KeyExists(REDISKEY_CONFIG) == false)
                                    ReadData(dataService);
                        }
                    }
                }
                catch { }
                finally { _tryGet.Value = null; }
            }
            return base.TryGet(key, out value);
        }

        public override void Set(string key, string value)
        {
            int n = key.LastIndexOf(':');
            if (n > 0)
            {
                string key1 = key.Substring(0, n);
                string key2 = key.Substring(n + 1);
                //ConfigDb.Instance.UpdateRow(key1, key2, value);
            }
            else
            {
                //ConfigDb.Instance.UpdateRow("", key, value);
            }
        }
    }
}
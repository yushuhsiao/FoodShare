/*
    實作 Microsoft.Extensions.Configuration.IConfigurationSource 與 Microsoft.Extensions.Configuration.ConfigurationProvider
    由 db 取得設定值
*/
using Microsoft.Extensions.Configuration;
using System;
using System.Data.SQLite;
using System.Threading;


namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class ServiceExtensions
    {
        public static IConfigurationBuilder AddSqliteAppSettings(this IConfigurationBuilder builder, bool defaultEnagleWrite = false)
        {
            builder.Add(new SqliteAppSettingsConfigurationProvider.ConfigurationSource() { DefaultEnagleWrite = defaultEnagleWrite });
            return builder;
        }
    }
}

namespace Microsoft.Extensions.Configuration
{

    public class SqliteAppSettingsConfigurationProvider : AppSettingBinder.Provider
    {
        internal class ConfigurationSource : AppSettingBinder.Source<SqliteAppSettingsConfigurationProvider>
        {
            public bool DefaultEnagleWrite { get; set; }

            public override void OnBuild(SqliteAppSettingsConfigurationProvider provider)
            {
                provider.EnagleWrite = DefaultEnagleWrite;
            }
        }

        private object _sync = new object();

        public bool EnagleWrite { get; set; }

        private Interlocked<IServiceProvider> _service = new Interlocked<IServiceProvider>();

        public override void OnInit(IServiceProvider service) => _service.Value = service;

        private void ReadData()
        {
            try
            {
                Data.Clear();
                foreach (var row in ConfigDb.Instance.ReadConfig())
                {
                    string key = AppSettingBinder.BuildKey(row.Key1, row.Key2, 0, 0);
                    Data[key] = row.Value;
                }
            }
            catch { }

        }

        private Interlocked_Int32 Version = new Interlocked_Int32();

        public override bool TryGet(string key, out string value)
        {
            lock (_sync)
            {
                if (Data.Count == 0 || Version.Value != ConfigDb.Instance.Version )
                {
                    ReadData();
                    Version.Value = ConfigDb.Instance.Version;
                }
            }
            var result = base.TryGet(key, out value);
            return result;
        }

        public override void Set(string key, string value)
        {
            if (EnagleWrite == false) return;
            int n = key.LastIndexOf(':');
            if (n > 0)
            {
                string key1 = key.Substring(0, n);
                string key2 = key.Substring(n + 1);
                ConfigDb.Instance.UpdateRow(key1, key2, value);
            }
            else
            {
                ConfigDb.Instance.UpdateRow("", key, value);
            }
        }
    }
}
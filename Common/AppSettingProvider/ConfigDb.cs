using Dapper;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace System.Data.SQLite
{
    // sqlite commands
    // select * from sqlite_master;
    // pragma table_info('Config');

    public class ConfigDb
    {
        private object _sync = new object();
        public static string FileName = "data.db";
        public static string DataPath { get; set; } = "Data";
        private static object init = new object();
        private static ConfigDb instance;
        public static ConfigDb Instance
        {
            get
            {
                lock (init)
                {
                    if (instance == null)
                        instance = new ConfigDb();
                    return instance;
                }
            }
        }


        public ConfigDb()
        {
        }

        private SQLiteConnection _OpenDb() => OpenDb(FileName);
        private static SQLiteConnection OpenDb(string filename, string basedir = null)
        {
            string path;
            if (basedir == null)
            {
                if (string.IsNullOrEmpty(DataPath))
                    path = Path.Combine(Environment.CurrentDirectory, filename);
                else
                    path = Path.Combine(Environment.CurrentDirectory, DataPath, filename);
            }
            else
                path = Path.Combine(basedir, filename);
            string cn = $"URI=file:{path};";
            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            SQLiteConnection conn = new SQLiteConnection(cn, parseViaFramework: true);
            try
            {
                conn.Open();
                return conn;
            }
            catch
            {
            }
            conn.ConnectionString = $"{conn.ConnectionString};Mode=ReadOnly;";
            conn.Open();
            return conn;
        }

        public SQLiteConnection OpenConfigDb => Instance._OpenDb();

        public IEnumerable<IDbConnection> OpenDb()
        {
            lock (_sync)
                using (var db = this._OpenDb())
                    yield return db;
        }

        public void UpdateRow(string key1, string key2, string value) => UpdateRow(new FoodShare.ConfigRow { Key1 = key1, Key2 = key2, Value = value });

        public void UpdateRow(FoodShare.ConfigRow row)
        {
            string sql = $@"
INSERT INTO {TableName<FoodShare.ConfigRow>.Value} (Key1, Key2, Value)
VALUES (@Key1, @Key2, @Value)
ON CONFLICT(Key1, Key2) DO UPDATE SET Value = @Value";

            lock (_sync)
                using (var db = this._OpenDb())
                using (var tran = db.BeginTransaction())
                {
                    tran.Execute(sql, row);
                    tran.Commit();
                }
            UpdateVersion();
        }

        public FoodShare.ConfigRow UpdateRow(FoodShare.ConfigRow row, FoodShare.ConfigRow old = null)
        {
            if (row == null) return row;
            lock (_sync)
                using (var db = this._OpenDb())
                using (var tran = db.BeginTransaction())
                {
                    FoodShare.ConfigRow r;
                    if (old == null)
                    {
                        r = tran.QueryFirst<FoodShare.ConfigRow>($@"
INSERT INTO {TableName<FoodShare.ConfigRow>.Value}
       ( Key1, Key2, Value)
VALUES (@Key1,@Key2,@Value);
SELECT * FROM {TableName<FoodShare.ConfigRow>.Value} WHERE Id = LAST_INSERT_ROWID();", row);
                    }
                    else
                    {
                        r = tran.QueryFirst<FoodShare.ConfigRow>($@"UPDATE {TableName<FoodShare.ConfigRow>.Value} SET
    Key1 = @Key1,
    key2 = @Key2,
    Value = @Value
WHERE Id = @Id;
SELECT * FROM {TableName<FoodShare.ConfigRow>.Value}
WHERE Id = @Id;", row);
                    }
                    tran.Commit();
                    UpdateVersion();
                    return r;
                }
        }

        public void DeleteRow(FoodShare.ConfigRow row)
        {
            lock (_sync)
                using (var db = this._OpenDb())
                using (var tran = db.BeginTransaction())
                {
                    tran.Execute($"delete from {TableName<FoodShare.ConfigRow>.Value} where Id=@Id", row);
                    tran.Commit();
                }
            UpdateVersion();
        }

        public FoodShare.ConfigRow[] ReadConfig()
        {
            lock (_sync)
                using (var db = _OpenDb())
                    return db.Query<FoodShare.ConfigRow>($"select * from {TableName<FoodShare.ConfigRow>.Value} order by Key1 asc, Key2 asc").ToArray();
        }

        private int _version;
        public int Version
        {
            get => Interlocked.CompareExchange(ref _version, 0, 0);
            set => Interlocked.Exchange(ref _version, value);
        }

        private int UpdateVersion() => Interlocked.Increment(ref _version);
    }
}

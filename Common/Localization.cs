using Dapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ViewLangExtensions
    {
        public static IServiceCollection AddViewLang(this IServiceCollection services/*, Action<SqlLocalizationOptions> setupAction = null*/, string basePath = null)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            //services.TryAddTransient(typeof(IStringLocalizer<>), typeof(SqlStringLocalizer<>));
            //services.AddSingleton<IStringLocalizerFactory, SqlStringLocalizerFactory>();
            //services.AddTransient(typeof(IStringLocalizer<>), typeof(SqlStringLocalizer<>));
            services.AddLocalization();
            //if (setupAction != null)
            //    services.Configure(setupAction);
            services.AddTransient<IViewLang, ViewLang>();
            services.AddSingleton<Languages>();
            services.AddTransient(GetRequestCulture);
            if (basePath == null)
            {
                basePath = AppDomain.CurrentDomain.FriendlyName;
                int n = basePath.LastIndexOf('.');
                if (n > 0)
                    basePath = basePath.Substring(n + 1);
                basePath = '/' + basePath;
            }
            services.Configure<ViewLangOptions>(opts => opts.BasePath = basePath);
            //services.Configure<>

            services.Configure<RequestLocalizationOptions>(options => options.RequestCultureProviders.Insert(0, new ClaimsRequestCultureProvider()));
            return services;
        }

        public static IServiceCollection ViewLangBasePath(this IServiceCollection services, string basePath)
        {
            services.Configure<ViewLangOptions>(opts => opts.BasePath = basePath);
            return services;
        }

        /// <summary>
        /// 變更 UseRequestLocalization 的行為, 改為支援所有語言
        /// </summary>
        public static IApplicationBuilder UseViewLang(this IApplicationBuilder app)
        {
            //try
            //{
            //    // 使用者自訂多國語系
            //    using (var db = SQLiteInit.OpenDb(ConfigDb.FileName))
            //        SQLiteInit.InitSchema<ViewLang>(db);
            //    //if (app.ApplicationServices.GetCookieRequestCultureProvider(out var p))
            //    //    p.CookieName = "Leader.Culture";
            //    ;
            //}
            //catch { }

            return app.UseRequestLocalization(new RequestLocalizationOptions()
            {
                SupportedCultures = CultureInfo.GetCultures(CultureTypes.AllCultures),
                SupportedUICultures = CultureInfo.GetCultures(CultureTypes.AllCultures)
            });
        }

        private static RequestCulture GetRequestCulture(IServiceProvider service) => service.GetService<IHttpContextAccessor>()?.HttpContext?.Features.Get<IRequestCultureFeature>()?.RequestCulture;

        private class ClaimsRequestCultureProvider : RequestCultureProvider
        {
            public override Task<ProviderCultureResult> DetermineProviderCultureResult(HttpContext httpContext)
            {
                return Task.FromResult<ProviderCultureResult>(default);
            }
        }

        private static bool GetCookieRequestCultureProvider(this IServiceProvider service, out CookieRequestCultureProvider p)
        {
            try
            {
                var opts = service.GetService<IOptions<RequestLocalizationOptions>>();
                foreach (var p1 in opts.Value.RequestCultureProviders)
                {
                    if (p1 is CookieRequestCultureProvider p2)
                    {
                        p = p2;
                        return true;
                    }
                }
            }
            catch { }
            p = default;
            return false;
        }

        private class ViewLangOptions
        {
            public string BasePath { get; set; }
        }

        private class ViewLang : IViewLang
        {
            private readonly IServiceProvider _service;
            public Languages Languages { get; }

            public string Path { get; set; }

            public CultureInfo Culture { get; set; }

            public bool InitLang;

            public ViewLang(IServiceProvider service)
            {
                var nav = service.GetService<NavigationManager>();
                var opt = service.GetService<IOptions<ViewLangOptions>>();
                Languages = service.GetService<Languages>();
                var p1 = opt?.Value?.BasePath;
                if (p1 != null)
                {
                    var p2 = nav.ToBaseRelativePath(nav.Uri);
                    int n2 = p2.IndexOf("?");
                    if (n2 > 0)
                        p2 = p2.Substring(0, n2);
                    if (p2.StartsWith('/') && p1.EndsWith('/'))
                        this.Path = $"{p1}{p2.Substring(1)}";
                    else if (p2.StartsWith('/') || p1.EndsWith('/'))
                        this.Path = $"{p1}{p2}";
                    else
                        this.Path = $"{p1}/{p2}";
                }
                try
                {
                    if (nav.Uri.Contains('?'))
                    {
                        var uri = new Uri(nav.Uri);
                        var query = QueryHelpers.ParseQuery(uri.Query);
                        this.InitLang = query.ContainsKey("InitLang");
                    }
                }
                catch { }
                _service = service;
                Culture = service.GetService<RequestCulture>()?.UICulture ?? Thread.CurrentThread.CurrentUICulture;
                if (Culture.LCID == 30724) Culture = CultureInfo.GetCultureInfo(31748);
            }

            public string this[string name, int? lcid] => Languages.GetText(this, name, lcid, name);

            public string this[string name, string defaultText, int? lcid] => Languages.GetText(this, name, lcid, defaultText);

            async Task IViewLang.SetCulture(CultureInfo culture)
            {
                try
                {
                    if (_service.GetCookieRequestCultureProvider(out var p))
                    {
                        var js = _service.GetService<IJSRuntime>();
                        string cn = p.CookieName;
                        string cv;
                        if (culture == null)
                            cv = ";Max-Age=0;"; // delete cookie
                        else
                            cv = CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(new _CultureInfo(culture.LCID)));
                        var cookie = $"{cn}={cv}; path=/"; // set cookie
                        await js.InvokeVoidAsync("eval", $"document.cookie='{cookie}'");
                        this.Culture = culture;

                        _service.GetService<NavigationManager>().Refresh(true);
                    }
                }
                catch
                {
                    ;
                }
            }

            private class _CultureInfo : CultureInfo
            {
                public _CultureInfo(int culture) : base(culture) { }

                // 處理 windows 和 linux 結果不一致的問題, IetfLanguageTag 不受平台影響
                public override string Name => base.Name switch
                {
                    "zh-CHT" => "zh-Hant",
                    "zh-CHS" => "zh-Hans",
                    _ => base.Name,
                };
            }
        }
    }
}
namespace System.Globalization
{
    public interface IViewLang
    {
        Languages Languages { get; }
        string Path { get; set; }
        CultureInfo Culture { get; set; }

        string this[string name, int? lcid = null] { get; }
        string this[string name, string defaultText, int? lcid = null] { get; }

        Task SetCulture(CultureInfo culture);
    }

    public class Languages
    {
        [TableName("Lang")]
        [DebuggerDisplay("{Path}:{Name}")]
        public class Row
        {
            public int Id { get; set; }
            public string Path { get; set; }
            public string Name { get; set; }
            public int LCID { get; set; }
            public string Text { get; set; }
        }

        private class LangTexts : Dictionary<int, string>
        {
            public LangTexts()
            {
                base[0] = null;
            }

            public bool GetText(int? lcid, out string text)
            {
                try
                {
                    if (lcid.HasValue)
                    {
                        if (base.TryGetValue(lcid.Value, out text))
                            return true;

                        if (this.GetText(CultureInfo.GetCultureInfo(lcid.Value), out text))
                            return true;
                    }
                }
                catch { }
                text = default;
                return false;
            }

            public bool GetText(CultureInfo culture, out string text)
            {
                if (culture != null)
                    foreach (var _lcid in culture.Parent())
                        if (this.TryGetValue(_lcid.LCID, out text))
                            return true;
                text = default;
                return false;
            }

            public bool TryGetText(int? lcid, CultureInfo culture, out string text)
            {
                if (this.GetText(lcid, out text))
                    return true;
                if (this.GetText(culture, out text))
                    return true;
                if (this.TryGetValue(0, out text))
                    return !string.IsNullOrEmpty(text);
                return false;
            }
        }

        [DebuggerDisplay("{Path}")]
        private class LangPage : Dictionary<string, LangTexts>
        {
            public string Name { get; }

            public LangPage Parent { get; }

            public Dictionary<string, LangPage> Childs = new Dictionary<string, LangPage>(StringComparer.OrdinalIgnoreCase);

            public LangPage() : base(StringComparer.OrdinalIgnoreCase) { }
            private LangPage(LangPage parent, string name) : base(StringComparer.OrdinalIgnoreCase)
            {
                Parent = parent;
                Name = name;
            }

            public string Path
            {
                get
                {
                    if (Parent == null)
                        return "/";
                    return Parent?.Path + (Parent.Parent == null ? "" : "/") + Name;
                }
            }

            public LangPage GetChild(string[] p, int index, bool init)
            {
                if (index < p.Length)
                {
                    string name = p[index];
                    if (this.Childs.TryGetValue(name, out var child) == false)
                        if (init)
                            this.Childs[name] = child = new LangPage(this, name);
                    return child?.GetChild(p, index + 1, init);
                }
                return this;
            }
        }

        private FoodShare.DataService _service;
        private IConfiguration _config;
        private ILogger _logger;
        private LangPage root1 = new LangPage();    // 從資源檔載入
        private LangPage root2 = new LangPage();    // 動態項目

        public List<CultureInfo> Actives { get; } = new List<CultureInfo>();

        private Interlocked<string> _settings1 = new Interlocked<string>();
        private Interlocked<int[]> _settings2 = new Interlocked<int[]>() { Value = Array.Empty<int>() };

        [AppSetting(SectionName = "System", Key = "Languages"), DefaultValue("1, 31748")]
        public int[] Settings
        {
            get
            {
                var value1 = _config.GetValue<string>() ?? "";
                if (_settings1.Exchange(value1) != value1)
                {
                    var value2 = value1.Split(',');
                    var value3 = new List<int>();
                    for (int i = 0; i < value2.Length; i++)
                        if (value2[i].ToInt32(out var n))
                            value3.AddOnce(n);
                    _settings2.Value = value3.ToArray();
                }
                return _settings2.Value;
            }
            set
            {
                // 會根據目前的 Actives 清單寫入設定值
                var value2 = new string[Actives.Count];
                for (int i = 0; i < Actives.Count; i++)
                    value2[i] = Actives[i].LCID.ToString();
                _config.SetValue(string.Join(',', value2));
                _settings1.Value = null;
                _settings2.Value = Array.Empty<int>();
            }
        }

        public Languages(FoodShare.DataService service)
        {
            _service = service;
            _config = service.GetService<IConfiguration<Languages>>();
            _logger = service.GetService<ILogger<Languages>>();
            foreach (var lcid in Settings)
            {
                try { Actives.Add(CultureInfo.GetCultureInfo(lcid)); }
                catch { }
            }
            if (Actives.Count == 0)
            {
                Actives.Add(CultureInfo.GetCultureInfo(1));
                Actives.Add(CultureInfo.GetCultureInfo(31748));
            }
            //Load();
        }

        private const string REDIS_KEY_VERSION = "Lang";
        private double REDIS_CHECK_INTERVAL = 30000;
        private double REDIS_TIMEOUT = 12 * 60 * 60;
        private Interlocked<string> version = new Interlocked<string>();
        private TimeCounter redis_timer = new TimeCounter();

        private void Load(IDbConnection db = null, LangPage page = null)
        {
            try
            {
                if (db == null)
                {
                    using (db = _service.OpenCoreDb())
                        Load(db, page);
                    return;
                }
                page = page ?? root1;

                var rows = db.Query<Languages.Row>($"SELECT * FROM {TableName<Languages.Row>.Value}");
                foreach (var row in rows)
                    SetText(page, row.Path, row.Name, row.LCID, row.Text);
                using (var redis = _service.OpenRedisConfig())
                {
                    string ver = redis.StringGet(REDIS_KEY_VERSION);
                    if (string.IsNullOrEmpty(ver))
                    {
                        ver = RandomValue.GetRandomString(20);
                        redis.StringSet(REDIS_KEY_VERSION, ver, TimeSpan.FromSeconds(REDIS_TIMEOUT));
                    }
                    version.Value = ver;
                }
            }
            catch (Exception ex) { _logger.LogError(ex, ex.Message); }
        }
        private void CheckLoad()
        {
            try
            {
                if (version.IsNull)
                    Load();
                else if (redis_timer.IsTimeout(REDIS_CHECK_INTERVAL, true))
                {
                    using (var redis = _service.OpenRedisConfig())
                    {
                        var oldver = version.Exchange(redis.StringGet(REDIS_KEY_VERSION));
                        if (oldver != version.Value)
                            Load();
                    }
                }
            }
            catch (Exception ex) { _logger.LogError(ex, ex.Message); }
        }


        /// <summary>
        /// 設定項目
        /// </summary>
        public void SetText(string path, string name, int lcid, string text) => SetText(root2, path, name, lcid, text);
        private void SetText(LangPage root, string path, string name, int lcid, string text)
        {
            var page = root.GetChild(split_path(path), 1, true);
            if (page.TryGetValue(name, out var n2) == false)
                n2 = page[name] = new LangTexts();
            n2[lcid] = text;
        }

        public virtual void WriteText(string path, string name, int lcid, string text)
        {
            SetText(path, name, lcid, text);
            using (var redis = _service.OpenRedisConfig())
                redis.KeyDelete(REDIS_KEY_VERSION);
        }

        private bool GetText(LangPage root, IViewLang viewLang, string name, int? lcid, string defaultText, out string text) => GetText(root, viewLang.Path, viewLang.Culture, name, lcid, defaultText, out text);
        //{
        //    for (LangPage page = root.GetChild(split_path(viewLang.Path), 1, false) ?? root; page != null; page = page.Parent)
        //    {
        //        if (page.TryGetValue(name, out var texts) && texts.TryGetText(lcid, viewLang.Culture, out text))
        //            return true;
        //        if (page == root)
        //            break;
        //    }
        //    text = default;
        //    return false;
        //}
        private bool GetText(LangPage root, string path, CultureInfo culture, string name, int? lcid, string defaultText, out string text)
        {
            for (LangPage page = root.GetChild(split_path(path), 1, false) ?? root; page != null; page = page.Parent)
            {
                if (page.TryGetValue(name, out var texts) && texts.TryGetText(lcid, culture, out text))
                    return true;
                if (page == root)
                    break;
            }
            text = default;
            return false;
        }
        public bool GetText(string path, string name, int? lcid, out string text) => GetText(root2, path, null, name, lcid, null, out text);

        public virtual string GetText(IViewLang viewLang, string name, int? lcid, string defaultText)
        {
            CheckLoad();
            name = name.Trim(false);
            defaultText = defaultText.Trim(false);
            string text;
            if (GetText(root2, viewLang, name, lcid, defaultText, out text) && !string.IsNullOrEmpty(text))
                return text;
            if (GetText(root1, viewLang, name, lcid, defaultText, out text))
                return text;
            return defaultText ?? name;
        }

        private static Dictionary<string, string[]> _split_path = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        [DebuggerStepThrough]
        private static string[] split_path(string path)
        {
            path = path ?? "";
            lock (_split_path)
            {
                if (_split_path.TryGetValue(path, out var split))
                    return split;
                if (path.StartsWith('/') == false || path.EndsWith('/') || path.Contains("//"))
                {
                    StringBuilder s = new StringBuilder(path);
                    s.Replace("//", "/");
                    int index;
                    while (s.Length > 0 && s[index = s.Length - 1] == '/')
                        s.Remove(index, 1);
                    if (s.Length == 0)
                        s.Insert(0, '/');
                    else if (s[0] != '/')
                        s.Insert(0, '/');
                }
                return _split_path[path] = path.Split('/');
            }
        }
    }

    [DebuggerStepThrough]
    public static class CultureInfoExtensions
    {
        /// <summary>
        /// 列舉所有上層
        /// </summary>
        public static IEnumerable<CultureInfo> Parent(this CultureInfo c)
        {
            for (var culture = c; ;)
            {
                yield return culture;
                if (culture.Parent == null) break;
                if (culture.Parent == culture) break;
                culture = culture.Parent;
            }
        }
    }
}
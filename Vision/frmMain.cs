using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace FoodShare
{
    public partial class frmMain : Form
    {
        private IServiceProvider _service;
        private IConfiguration _config;
        private const string ConfigSection = "System";

        [AppSetting(SectionName = ConfigSection), DefaultValue(false)]
        public bool FullScreenOnStart
        {
            get => _config.GetValue<bool>();
            set => _config.SetValue(value);
        }

        [AppSetting(SectionName = ConfigSection), DefaultValue("")]
        public string StartPage
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }

        [AppSetting(SectionName = ConfigSection), DefaultValue("FoodShare")]
        public string Title
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }

        public static void Initialize() => ApplicationConfiguration.Initialize();

        public void Run(WebApplication app) => Application.Run(this);

        public frmMain(IServiceProvider service)
        {
            _service = service;
            _config = _service.GetService<IConfiguration<frmMain>>();
            InitializeComponent();
            this.Text = Title ?? this.Text;
            //BackColor = System.Drawing.Color.Black;
            var env = service.GetService<IHostEnvironment>();
            if (env.IsDevelopment())
                this.ClientSize = new System.Drawing.Size(1024, 768);
            else
            {
                if (FullScreenOnStart)
                    this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
            }
            var server = service.GetService<IServer>();
            var address = server.Features.Get<IServerAddressesFeature>();
            try
            {
                foreach (var p1 in address.Addresses)
                {
                    int n = p1.LastIndexOf(':');
                    if (n >= 0)
                    {
                        string p2 = p1.Substring(n + 1);
                        if (p2.ToInt32(out int p3))
                        {
                            webView.Source = new Uri($"http://localhost:{p3}/{StartPage}", UriKind.Absolute);
                            webView.CoreWebView2InitializationCompleted += Webview_CoreWebView2InitializationCompleted;
                            break;
                        }
                    }
                }
            }
            catch { }
        }

        private void Webview_CoreWebView2InitializationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            var webview = sender as Microsoft.Web.WebView2.WinForms.WebView2;
            if (webview.CoreWebView2 != null)
            {
                webview.CoreWebView2.Settings.IsZoomControlEnabled = false; // 禁用縮放控制
                webview.CoreWebView2.Settings.IsSwipeNavigationEnabled = false;//觸控螢幕上的滑動手勢導航
                //webview.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
                webview.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                //
                webview.CoreWebView2.Settings.IsPinchZoomEnabled = false; // 禁用雙指縮放 
                webview.CoreWebView2.Settings.IsReputationCheckingRequired = false;
                webview.CoreWebView2.Settings.IsNonClientRegionSupportEnabled = false;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Show();
        }

        public void Minimize()
        {
            if (this.InvokeRequired)
                this.Invoke(Minimize);
            else
                this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
        }

        public void ToggleFullScreen()
        {
            if (this.InvokeRequired)
                this.Invoke(ToggleFullScreen);
            else
            {
                this.WindowState = FormWindowState.Maximized;
                if (this.FormBorderStyle == FormBorderStyle.None)
                    this.DisableFullScreen();
                else
                    this.EnableFullScreen();
            }
        }

        public void EnableFullScreen()
        {
            if (this.InvokeRequired)
                this.Invoke(ToggleFullScreen);
            else
            {
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;
                this.Hide();
                this.Show();
            }
        }

        public void DisableFullScreen()
        {
            if (this.InvokeRequired)
                this.Invoke(ToggleFullScreen);
            else
            {
                this.WindowState = FormWindowState.Maximized;
                if (this.FormBorderStyle == FormBorderStyle.None)
                    this.FormBorderStyle = FormBorderStyle.Sizable;
            }
        }
    }
}

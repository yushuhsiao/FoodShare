using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel;

namespace FoodShare
{
    public partial class MainWindow : Window
    {
        private IServiceProvider _service;
        private IConfiguration _config;
        private ILogger _logger;
        private const string ConfigSection = "System";

        [AppSetting(SectionName = ConfigSection), DefaultValue("")]
        public string StartPage
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }

        [AppSetting(SectionName = ConfigSection), DefaultValue("FoodShare")]
        public string WindowTitle
        {
            get => _config.GetValue<string>();
            set => _config.SetValue(value);
        }

        public MainWindow(IServiceProvider service)
        {
            _service = service;
            _config = _service.GetService<IConfiguration<MainWindow>>();
            _logger = _service.GetService<ILogger<MainWindow>>();
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.Title = WindowTitle ?? this.Title;

            var url = "";
            try
            {
                var server = service.GetService<IServer>();
                var address = server.Features.Get<IServerAddressesFeature>();
                foreach (var p1 in address.Addresses)
                {
                    int n = p1.LastIndexOf(':');
                    if (n >= 0)
                    {
                        string p2 = p1.Substring(n + 1);
                        if (p2.ToInt32(out int p3))
                        {
                            url = $"http://localhost:{p3}/{StartPage}";
                            break;
                        }
                    }
                }
            }
            catch { }
            //try
            //{
            //    var webview = new AvaloniaWebView.WebView();
            //    webview.Url = new Uri(url, UriKind.Absolute);
            //    base.Content = webview;
            //}
            //catch (Exception ex) { _logger.LogError(ex); }
            try
            {
                WebView = new AvaloniaWebView.WebView(service);
                WebView.WebMessageReceived += WebMessageReceived;
                WebView.NavigationCompleted += NavigationCompleted;
                WebView.Url = new Uri(url, UriKind.Absolute);
                base.Content = WebView;
            }
            catch (Exception ex) { _logger.LogError(ex, ex.Message); }
        }

        public AvaloniaWebView.WebView WebView { get; set; }

        private void NavigationCompleted(object sender, WebViewCore.Events.WebViewUrlLoadedEventArg e)
        {
        }

        private void WebMessageReceived(object sender, WebViewCore.Events.WebViewMessageReceivedEventArgs e)
        {
        }
    }
}
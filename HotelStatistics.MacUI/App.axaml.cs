using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;

using HotelStatistics.MacUI.ViewModels;
using HotelStatistics.MacUI.Views;
using System.Net;
using System.Text;
using System;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelStatistics.MacUI;

public partial class App : Application
{
    private static string cookie = string.Empty;
    private static string cookieXC = string.Empty;



    public static string CookieUpdateDate
    {
        get
        {
            var last = string.Empty;
            var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefile");
            if (System.IO.File.Exists(cookieFilePath))
               last= System.IO.File.GetLastWriteTime(cookieFilePath).ToString("yyyy-MM-dd");
            return last;
        }
    }
    /// <summary>
    /// https://ebooking.ctrip.com/home/mainland  酒店服务平台
    /// </summary>
    public static string CookieValue
    {
        get
        {
            var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefile");
            if (System.IO.File.Exists(cookieFilePath))
                cookie = System.IO.File.ReadAllText(cookieFilePath);
            return cookie;
        }
        set
        {

            var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefile");
            if (!System.IO.File.Exists(cookieFilePath))
            {
                using var _ = System.IO.File.Create(cookieFilePath);
            }
            System.IO.File.WriteAllText(cookieFilePath, value);
            cookie = value;
        }
    }
    /// <summary>
    /// https://hotels.ctrip.com/  携程官网
    /// </summary>
    public static string CookieValueXC
    {
        get
        {
            var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefileXC");
            if (System.IO.File.Exists(cookieFilePath))
                cookieXC = System.IO.File.ReadAllText(cookieFilePath);
            return cookieXC;
        }
        set
        {

            var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefileXC");
            if (!System.IO.File.Exists(cookieFilePath))
            {
                using var _ = System.IO.File.Create(cookieFilePath);
            }
            System.IO.File.WriteAllText(cookieFilePath, value);
            cookieXC = value;
        }
    }
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        string url = "http://127.0.0.1:8081/";

        // 创建并启动服务器
        var server = new CorsHttpListener(url);
        server.Start();

    }


    public override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel()
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainViewModel()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}

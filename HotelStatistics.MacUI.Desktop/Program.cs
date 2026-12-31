using System;

using Avalonia;
using HotelStatistics.MacUI;
using HotelStatistics.Tools;

namespace HotelStatistics.MacUI.Desktop;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        //本地库建表 -> 读取已保存的登录凭证 -> 启动凭证接收服务（浏览器扩展推送用）
        DBTools.EnsureSchemaAsync().GetAwaiter().GetResult();
        CookieStore.Initialize();
        LocalServer.Start();

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

}

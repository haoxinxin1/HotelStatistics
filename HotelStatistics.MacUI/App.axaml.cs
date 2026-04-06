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
using HotelStatistics.MacUI.Model;
using HotelStatistics.Tools.ResponseData;

namespace HotelStatistics.MacUI;

public partial class App : Application
{

    private static string cookieValueCtrip = string.Empty;
    private static string cookieValueXC = string.Empty;


    public static async Task<string> GetCookieValueCtrip()
    {
        if(!string.IsNullOrEmpty(cookieValueCtrip)) return cookieValueCtrip;
        var data = await Tools.HttpHelper.Get<ResponseData<string>>($"{Tools.GlobalData.BaseServerUrl}cookie/ctrip");
        if (data == null) return string.Empty;
        if (data.Code == 0 && !string.IsNullOrEmpty(data.Data)) return data.Data;
        return string.Empty;
    }
    public static async Task<string> GetCookieValueXC()
    {
        if(!string.IsNullOrEmpty(cookieValueXC)) return cookieValueXC;
        var data=await Tools.HttpHelper.Get<ResponseData<string>>($"{Tools.GlobalData.BaseServerUrl}cookie/xiecheng");
        if (data == null)return string.Empty;
        if (data.Code == 0 &&!string.IsNullOrEmpty(data.Data)) return data.Data;
        return string.Empty;
    }
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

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

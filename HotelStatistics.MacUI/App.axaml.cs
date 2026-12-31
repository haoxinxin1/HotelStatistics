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
    public static Task<string> GetCookieValueCtrip()
        => Task.FromResult(CookieStore.CookieCtrip.ToString());

    public static Task<string> GetCookieValueXC()
        => Task.FromResult(CookieStore.CookieXieCheng.ToString());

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

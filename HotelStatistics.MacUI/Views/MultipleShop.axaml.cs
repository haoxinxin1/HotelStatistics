using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Markup.Xaml;

namespace HotelStatistics.MacUI.Views;

public partial class MultipleShop : UserControl
{
    public MultipleShop()
    {
        InitializeComponent();
        this.DataContext = new ViewModels.MultipleShopViewModel();
    }
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if(this.DataContext is ViewModels.MultipleShopViewModel vm)
        {
            vm.NotificationManager= new WindowNotificationManager(TopLevel.GetTopLevel(this)!);
        }
    }
}
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace HotelStatistics.MacUI.Views;

public partial class MultipleShop : UserControl
{
    public MultipleShop()
    {
        InitializeComponent();
        
        this.DataContext = new ViewModels.MultipleShopViewModel();
    }
}
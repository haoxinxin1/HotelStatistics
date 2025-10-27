using Avalonia.Controls;

namespace HotelStatistics.MacUI.Views;

public partial class MainWindow : Window
{
    public static MainWindow SELF;
    public MainWindow()
    {
        InitializeComponent();
        SELF = this;
    }
}

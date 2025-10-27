using Avalonia.Controls;
using System.Net.Http;
using System.Text;
using System;
using HotelStatistics.MacUI.Model;
using System.Linq;
using System.Threading.Tasks;
using Material.Dialog;
using Material.Dialog.Enums;
using Material.Dialog.Icons;
using System.Net;
using System.Collections.Generic;
using Avalonia.Threading;
using System.Diagnostics;

namespace HotelStatistics.MacUI.Views;

public partial class MainView : UserControl
{
    /// <summary>
    /// //退房单数
    /// </summary>
    private int checkOutCount;
    /// <summary>
    /// 新增点评数
    /// </summary>
    private int newAddCount;
    /// <summary>
    /// 5分数量
    /// </summary>
    private int satisfiedCount;

    public MainView()
    {
        InitializeComponent();
    }

}

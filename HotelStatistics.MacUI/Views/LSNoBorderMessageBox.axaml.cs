using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;

namespace HotelStatistics.MacUI;

public partial class LSNoBorderMessageBox : Window
{ /// <summary>
  /// 消息结果
  /// </summary>
    public bool DialogResult { get; set; }

    /// <summary>
    /// 消息窗口 
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="message">消息内容</param>
    /// <param name="showType">显示方式  1- 单按钮   2-双按钮 </param>
    public LSNoBorderMessageBox(string title = "提示", string message = "", string comfirm = "确认", string cancel = "取消", int showType = 1)
    {
        InitializeComponent();

        this.title.Text = title;
        this.mesage.Text = message;
        this.singleBtn.Content = comfirm;
        this.comfirmBtn.Content = comfirm;
        this.cancelBtn.Content = cancel;
        if (showType > 1)
        {
            singleBtn.IsVisible = false;
            doubleBtn.IsVisible = true;
        }
        else
        {
            singleBtn.IsVisible = true;
            doubleBtn.IsVisible = false;
        }
    }

    private void LSNoBorderMessageBox_PreviewKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            DialogResult = true;
            this.Close();
        }
        else if (e.Key == Key.Escape)
        {
            DialogResult = false;
            this.Close();
        }
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        DialogResult = false;
        this.Close();
    }

    private void ComfirmButton_Click(object? sender, RoutedEventArgs e)
    {
        DialogResult = true;
        this.Close();
    }
}
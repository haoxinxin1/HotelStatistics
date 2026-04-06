using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia;
using Avalonia.Threading;
using HotelStatistics.MacUI.Views;
using Material.Dialog;
using Material.Dialog.Enums;
using Material.Dialog.Icons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Utils
{
    internal static class ApplicationUtil
    {
        public static void ShowDialog(string title)
        {
            try
            {
                Dispatcher.UIThread.Post(() =>
                {
                    try
                    {

                        DialogHelper.CreateAlertDialog(new AlertDialogBuilderParams
                        {
                            SupportingText = title,
                            DialogIcon = DialogIconKind.Error,
                            DialogButtons = DialogHelper.CreateSimpleDialogButtons(DialogButtonsEnum.Ok)
                        }).ShowDialog(MainWindow.SELF);
                    }
                    catch (Exception e)
                    {

                        throw;
                    };
                });
            }
            catch (Exception e)
            {

                throw;
            }
        }
        public static async void  ShowDialog(string title,string cotent,string url)
        {
            var linkButton = new HyperlinkButton
            {
                Content = cotent,
                NavigateUri = new Uri(url),
                Cursor = new Cursor(StandardCursorType.Hand),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                Background = Brushes.Transparent,
                Foreground = Brushes.DodgerBlue,
                BorderThickness = new Thickness(0)
            };

            var result = await DialogHelper.CreateCustomDialog(
               new CustomDialogBuilderParams
               {
                   SupportingText = "登录凭证失效",
                   Content= linkButton,
                   DialogIcon = DialogIconKind.Error,
                   DialogButtons = DialogHelper.CreateSimpleDialogButtons(DialogButtonsEnum.Ok)
               }
           ).Show();
        }
    }
}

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
    }
}

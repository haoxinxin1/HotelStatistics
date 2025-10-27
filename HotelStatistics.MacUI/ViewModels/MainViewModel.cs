using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using HotelStatistics.MacUI.Model;
using Material.Dialog.Enums;
using Material.Dialog.Icons;
using Material.Dialog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using HotelStatistics.MacUI.Views;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace HotelStatistics.MacUI.ViewModels;

public partial class MainViewModel : ViewModelBase
{



    public MainViewModel()
    {
        PreWeekHander();
        lastUpdateCookieDate = App.CookieUpdateDate;
    }
    public bool RunStatus { get; set; }

    [ObservableProperty]
    private string lastUpdateCookieDate;
    /// <summary>
    /// 新增点评数
    /// </summary>
    [ObservableProperty]
    private int? newAddCount;
    /// <summary>
    /// 5分数量
    /// </summary>
    [ObservableProperty]
    private int? satisfiedCount;
    [ObservableProperty]
    public double? reviewsProbability;
    [ObservableProperty]
    public double? satisfiedProbability;

    /// <summary>
    /// //退房单数
    /// </summary>
    [ObservableProperty]
    public int? checkOutCount;

    [ObservableProperty]
    private DateTimeOffset startDate;
    [ObservableProperty]
    public DateTimeOffset endDate;


    [RelayCommand]
    public async void Calculate()
    {
        this.RunStatus = true;
        this.CheckOutCount = null;
        this.NewAddCount = null;
        this.SatisfiedCount = null;
        this.ReviewsProbability = null;
        this.SatisfiedProbability = null;

        if (string.IsNullOrEmpty(App.CookieValue))
        {
            ShowDialog("请更新登录凭证");
            return;
        }
        var _ = Task.Run(() =>
        {
            try
            {
                var startDate = string.Empty;
                var endDate = string.Empty;
                Dispatcher.UIThread.Post(async () =>
                {

                    if (this.StartDate == default)
                    {
                        ShowDialog("未输入开始日期1");
                        return;
                    }
                    if (this.EndDate == default)
                    {
                        ShowDialog($"未输入结束日期1");
                        return;
                    }
                    startDate = StartDate.ToString("yyyy-MM-dd");
                    endDate = EndDate.ToString("yyyy-MM-dd");


                    if (string.IsNullOrEmpty(startDate))
                    {
                        ShowDialog($"未输入开始日期2");
                        return;

                    }
                    if (string.IsNullOrEmpty(endDate))
                    {
                        ShowDialog($"未输入结束日期2");
                        return;
                    }

                    var t1 = Task.Run(() => GetCheckOutCount(startDate, endDate));
                    var t2 = Task.Run(() => GetNewAddCount(startDate, endDate));

                    Task.WaitAll(t1, t2);


                    if (NewAddCount != null && CheckOutCount != null)
                    {
                        this.ReviewsProbability = Math.Round((NewAddCount.Value * 1.0 / CheckOutCount.Value) * 100, 2);
                    }
                    if (SatisfiedCount != null && CheckOutCount != null)
                    {

                        SatisfiedProbability = Math.Round((SatisfiedCount.Value * 1.0 / CheckOutCount.Value) * 100, 2);
                    }

                    this.RunStatus = false;
                });
            }
            catch (Exception e)
            {

                throw;
            }
        });

    }

    /// <summary>
    /// 设置为上周
    /// </summary>
    //public IRelayCommand PreWeekHanderCommand => new AsyncRelayCommand(PreWeekHander);
    [RelayCommand]
    public async void PreWeekHander()
    {
        await Task.Run(() =>
        {
            var date = DateTime.Now;
            var m = (date.DayOfWeek == DayOfWeek.Sunday ? (DayOfWeek)7 : date.DayOfWeek) - DayOfWeek.Monday;
            var s = (date.DayOfWeek == DayOfWeek.Sunday ? (DayOfWeek)7 : date.DayOfWeek) - (DayOfWeek)7;
            var Mon = date.AddDays((-7 - m));
            var Sun = date.AddDays((-7 - s));
            StartDate = new DateTimeOffset(Mon);
            EndDate = new DateTimeOffset(Sun);
        });
    }


    [RelayCommand]
    private async void PreMonthHander()
    {
        await Task.Run(() =>
        {
            var date = DateTime.Now;
            var start = date.AddDays(1 - date.Day).AddMonths(-1);
            var end = date.AddDays(1 - date.Day).AddDays(-1);
            StartDate = new DateTimeOffset(start);
            EndDate = new DateTimeOffset(end);
        });
    }


    /// <summary>
    /// 获取退房单数
    /// </summary>
    private async Task GetCheckOutCount(string startDate, string endDate)
    {
        try
        {

            var requestFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "allOrderList.json");
            if (!System.IO.File.Exists(requestFilePath))
            {

                ShowDialog($"未找到请求体文件allOrderList.json！");
                return;
            }
            var requestJson = System.IO.File.ReadAllText(requestFilePath);
            requestJson = requestJson.Replace("$dateStart$", startDate).Replace("$dateEnd$", endDate);

            var orders = new List<Order>();

            var url = "https://ebooking.ctrip.com/ebkorderv2/api/order/domestic/allOrderList";
            var pageIndex = 0;
            while (true)
            {
                pageIndex++;
                var requestJsonTemp = requestJson.Replace("$pageIndex$", pageIndex.ToString());
                var response = await GetRespnseData(url, requestJsonTemp, App.CookieValue);

                Welcome<CheckOutData>? ordersItem = null;
                try
                {
                    ordersItem = System.Text.Json.JsonSerializer.Deserialize<Welcome<CheckOutData>>(response);
                }
                catch (Exception ex)
                {

                    ShowDialog($"数据转换错误:{ex.Message}");

                    return;
                }
                orders.AddRange(ordersItem.Data.Orders);

                if (orders.Count >= ordersItem.Data.Total)
                {
                    break;
                }

            }

            this.CheckOutCount = orders.Count(i =>
                 i.OrderStatusDisplay?.Trim() != "已取消" &&
                 (i.AllinanceName?.Trim() == "ctrip" || i.AllinanceName?.Trim() == "IBU"));

        }
        catch (Exception e)
        {
            ShowDialog($"获取退房单数失败:{e.Message}");
            return;
        }
        Debug.Write("over 获取退房单数");
    }
    /// <summary>
    /// 新增点评数
    /// </summary>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    /// <returns></returns>
    private async Task GetNewAddCount(string startDate, string endDate)
    {
        try
        {

            var requestFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "getCommentList.json");
            if (!System.IO.File.Exists(requestFilePath))
            {

                ShowDialog("未找到请求体文件getCommentTemplates.json！");
                return;
            }
            var requestJson = System.IO.File.ReadAllText(requestFilePath);
            requestJson = requestJson.Replace("$startDate$", startDate).Replace("$endDate$", endDate);

            var url = "https://ebooking.ctrip.com/restapi/soa2/26353/getCommentList?_fxpcqlniredt=09031056217259711651&x-traceID=09031056217259711651-1761481750888-9125754";


            var addNewCount = 0;//新增点评数
            var satisfiedCount = 0;//5分数量
                                   //channelSource=1:携程,channelSource=9:去哪,channelSource=8:同程旅行,channelSource=7:智行
            foreach (var item in new int[] { 1/*, 9, 8, 7 */})
            {
                var requestJsonChannelTemp = requestJson.Replace("$channelSource$", item.ToString());
                var pageIndex = 0;
                while (true)
                {
                    pageIndex++;
                    var requestJsonTemp = requestJsonChannelTemp.Replace("$pageIndex$", pageIndex.ToString());
                    var response = await GetRespnseData(url, requestJsonTemp, App.CookieValue);

                    CommentTemplatesData? data = null;
                    try
                    {
                        data = System.Text.Json.JsonSerializer.Deserialize<CommentTemplatesData>(response);
                        if (data != null)
                        {
                            if (pageIndex == 1)
                                addNewCount += data.CommentCount;
                            satisfiedCount += data.Commentlist.Count(i => i.AvgScore >= 5);
                        }
                    }
                    catch (Exception ex)
                    {

                        ShowDialog($"数据转换错误:{ex.Message}");

                        return;
                    }

                    if (data.CurrentPageIndex >= data.PageCount)
                    {
                        break;
                    }
                }

            }
            this.NewAddCount = addNewCount;
            this.SatisfiedCount = satisfiedCount;
        }
        catch (Exception e)
        {
            ShowDialog($"获取新增点评数失败:{e.Message}");
            return;
        }
    }

    private async Task<string> GetRespnseData(string url, string requestBody, string cookie)
    {

        var random = new Random();
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));
        httpClient.DefaultRequestHeaders.Add("User-Agent", string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));

        if (string.IsNullOrEmpty(cookie))
        {
            ShowDialog("请更新登录凭证");
            return "";
        }
        httpClient.DefaultRequestHeaders.Add("Cookie", cookie);
        //string requestJson = string.Empty;
        //try
        //{
        //    requestJson = System.Text.Json.JsonSerializer.Serialize(requestBody);
        //}
        //catch (Exception)
        //{

        //}
        var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(url, content);


        // 读取返回结果
        var responseContent = await response.Content.ReadAsStringAsync();

        return responseContent;
    }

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

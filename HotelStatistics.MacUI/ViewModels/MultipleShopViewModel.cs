using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelStatistics.MacUI.Converter;
using HotelStatistics.MacUI.DBModel;
using HotelStatistics.MacUI.Model;
using HotelStatistics.MacUI.Utils;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace HotelStatistics.MacUI.ViewModels
{
    public enum MultipleSeachDateType
    {
        Week,
        Fortnight,
        Month,
    }
    public partial class MultipleShopViewModel : ViewModelBase
    {
        private (string name, string id)[] hotelIds = new (string, string)[]
        {
            ("北京王府井绿发智选假日酒店","112903238"),
            ("北京东直门智选假日酒店","436921"),
            ("北京昆泰嘉华酒店","429533"),
            ("北京朝阳门雅宝路亚朵酒店","48611068"),
            ("北京天安门王府井步行街亚朵酒店","80949097"),
            ("北京王府井天伦王朝酒店","419461"),
            ("北京天伦松鹤大饭店","443694"),
            ("北京丽亭酒店（王府井店）","425031"),

        };
        public MultipleShopViewModel()
        {
            foreach (var item in hotelIds)
            {
                var adder = new MultipleShopStatistics
                {
                    ShopName = item.name,
                };
                this.StatisticsData.Add(adder);
            }

            this.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(SeachStartDate) || args.PropertyName == nameof(DateType))
                {
                }
            };
        }
        [ObservableProperty]
        private DateTimeOffset seachStartDate = DateTime.Now;

        public ObservableCollection<DateTimeOffset> Dates { get; } = new ObservableCollection<DateTimeOffset>();
        public DateTimeOffset SeachEndDate
        {
            get
            {
                switch (DateType)
                {
                    case MultipleSeachDateType.Week:
                        return SeachStartDate.AddDays(7).AddDays(1);
                    case MultipleSeachDateType.Fortnight:
                        return SeachStartDate.AddDays(15).AddDays(1);
                    case MultipleSeachDateType.Month:
                        return SeachStartDate.AddMonths(1).AddDays(1);
                    default:
                        return SeachStartDate.AddDays(7).AddDays(1);
                }
            }
        }
        [ObservableProperty]
        private DateTimeOffset? contrastDate;
        [ObservableProperty]
        private MultipleSeachDateType dateType = MultipleSeachDateType.Week;

        public ObservableCollection<MultipleShopStatistics> StatisticsData { get; set; } = new ObservableCollection<MultipleShopStatistics>();

        [RelayCommand]
        public async Task Export()
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var filePath = Path.Combine(desktop, $"{DateTime.Now.ToString("yy-MM-dd-HH")}.xls");

            CreateSheetAndCell_BaseOne(filePath);
        }
        private void CreateSheetAndCell_BaseOne(string filePathAndName)
        {
            if (string.IsNullOrEmpty(filePathAndName)) return;

            //创建workbook，说白了就是在内存中创建一个Excel文件
            IWorkbook workbook = new HSSFWorkbook();
            //要添加至少一个sheet,没有sheet的excel是打不开的
            ISheet sheet1 = workbook.CreateSheet("sheet1");


            var rowIndex = 0;
            IRow rowDate = sheet1.CreateRow(rowIndex++);//添加第1行,注意行列的索引都是从0开始的
            var dateIndex = 2;
            foreach (var row in Dates)
            {
                var cell = rowDate.CreateCell(dateIndex++);
                cell.SetCellValue(row.ToString("yy-MM-dd"));
            }



            foreach (var item in StatisticsData)
            {
                sheet1.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(rowIndex, rowIndex + 1, 0, 0));
                IRow row1 = sheet1.CreateRow(rowIndex++);
                IRow row2 = sheet1.CreateRow(rowIndex++);

                var priceIndex = 2;

                var cellname = row1.CreateCell(0);
                cellname.SetCellValue(item.ShopName);
                var celldes1 = row1.CreateCell(1);
                celldes1.SetCellValue("查询数据");
                var celldes2 = row2.CreateCell(1);
                celldes2.SetCellValue("历史数据");

                foreach (var priceData in item.Prices)
                {

                    var cell1 = row1.CreateCell(priceIndex);
                    cell1.SetCellValue(priceData.Value);
                    var cell2 = row2.CreateCell(priceIndex++);
                    if (priceData.History.HasValue)
                        cell2.SetCellValue(priceData.History.Value);
                }
            }





            //写入文件
            using (FileStream file = new FileStream(filePathAndName, FileMode.Create))
            {
                workbook.Write(file);
            }

        }

        [RelayCommand]
        private async Task Seach()
        {

            Dates.Clear();
            for (var i = SeachStartDate; i < SeachEndDate; i = i.AddDays(1))
            {
                Dates.Add(i);
            }

            foreach (var item in StatisticsData)
            {
                item.Prices.Clear();
            }

            try
            {
                List<ShopPriceData> historyData = new List<ShopPriceData>();
                if (ContrastDate.HasValue)
                {
                    using var httpClient = new HttpClient();

                    var getParSeachEndDate = SeachEndDate.AddDays(1);
                    var getContrastDate = ContrastDate.Value;
                    var geturl = $"http://101.43.42.23:5000/XC/GetData?" +
                        $"SeachStartDate={SeachStartDate.Year}-{SeachStartDate.Month}-{SeachStartDate.Day}&" +
                        $"SeachEndDate={getParSeachEndDate.Year}-{getParSeachEndDate.Month}-{getParSeachEndDate.Month}&" +
                        $"ContrastDate={getContrastDate.Year}-{getContrastDate.Month}-{getContrastDate.Day}";
                    var response = await httpClient.GetAsync(geturl);
                    var result = await response.Content.ReadAsStringAsync();
                    var hotelPriceData = System.Text.Json.JsonSerializer.Deserialize<ResponseData<ShopPriceData[]>>(result);
                    if (hotelPriceData != null && hotelPriceData.Data != null)
                        historyData.AddRange(hotelPriceData.Data);
                }



                var requestFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RequestJson", "ctGetHotelPriceCalendar.json");
                if (!System.IO.File.Exists(requestFilePath))
                {

                    ApplicationUtil.ShowDialog($"未找到请求体文件ctGetHotelPriceCalendar.json！");
                    return;
                }
                var requestJson = System.IO.File.ReadAllText(requestFilePath);
                requestJson = requestJson.Replace("$dateStart$", SeachStartDate.ToString("yyyy-MM-dd")).Replace("$dateEnd$", SeachEndDate.ToString("yyyy-MM-dd"));


                var url = "https://m.ctrip.com/restapi/soa2/28820/ctGetHotelPriceCalendar?_fxpcqlniredt=09031056217259711651&x-traceID=09031056217259711651-1774439245637-1726504";
                var pageIndex = 0;


                if (string.IsNullOrEmpty(App.CookieValueXC))
                {
                    ApplicationUtil.ShowDialog("请更新登录凭证 3FE105195834");
                    return;
                }

                var tasks = hotelIds.Select(async item =>
                {
                    var requestData = requestJson.Replace("$hotelIds$", item.id);
                    var response = await InterUtils.GetRespnseData(url, requestData, App.CookieValueXC);
                    HotelPriceData? hotelPriceData = null;
                    try
                    {
                        hotelPriceData = System.Text.Json.JsonSerializer.Deserialize<HotelPriceData>(response);
                    }
                    catch (Exception ex)
                    {
                        ApplicationUtil.ShowDialog($"数据转换错误:{ex.Message}");
                        return;
                    }

                    if (hotelPriceData == null || hotelPriceData.HtlSpiderActionErrorCode == 203)
                    {
                        ApplicationUtil.ShowDialog("请更新登录凭证  A2EF08034620");
                        return;
                    }

                    if (hotelPriceData?.Data?.PriceCalendarInfos == null) return;
                    var sd = StatisticsData.FirstOrDefault(x => x.ShopName == item.name);
                    if (sd == null) return;
                    for (var isd = seachStartDate; isd < SeachEndDate; isd = isd.AddDays(1))
                    {
                        var p = hotelPriceData.Data.PriceCalendarInfos.FirstOrDefault(i => i.Date == isd);
                        if (p != null && p.MinPriceValue.HasValue)
                        {
                            var ader = new PriceData()
                            {
                                Date = isd,
                                Value = p.MinPriceValue.Value
                            };
                            sd.Prices.Add(ader);
                            ader.History = historyData.FirstOrDefault(i => i.ShopId == item.id && i.Date == isd)?.Price;
                        }
                    }
                });
                await Task.WhenAll(tasks);




            }
            catch (Exception e)
            {
                ApplicationUtil.ShowDialog($"爬取价格数据失败:{e.Message}");
                return;
            }
            Debug.Write("over 爬取价格数据失败");
        }
    }
    //创建Sheet和给单元格添加数据【基础1】



    public partial class MultipleShopStatistics : ViewModelBase
    {
        public int Id { get; set; }
        [ObservableProperty]
        private string? shopName;


        public ObservableCollection<PriceData> Prices { get; } = new ObservableCollection<PriceData>();
        [ObservableProperty]
        private double? expectedData;
        [ObservableProperty]
        private double? hositoryData;


    }

    public class PriceData
    {
        public DateTimeOffset Date { get; set; }
        public double Value { get; set; }
        public double? History { get; set; }

        public double? Diff
        {
            get
            {
                if(History==null || Value==0 || History ==0 )return null;
                return Value-History;
            }
        }
    }
}

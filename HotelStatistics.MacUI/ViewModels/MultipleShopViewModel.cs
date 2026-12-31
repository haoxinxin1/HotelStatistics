using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelStatistics.MacUI.Converter;
using HotelStatistics.MacUI.Model;
using HotelStatistics.MacUI.Utils;
using HotelStatistics.Tools;
using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.ResponseData;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SixLabors.Fonts.Tables.AdvancedTypographic;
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
using System.Web;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        PriceData? selectPriceDataCache;
        public WindowNotificationManager? NotificationManager { get; set; }
        public MultipleShopViewModel()
        {
            foreach (var item in Tools.GlobalData.HotelIds)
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
                    Dates.Clear();
                    for (var i = SeachStartDate; i < SeachEndDate; i = i.AddDays(1))
                    {
                        Dates.Add(i);
                    }
                }
                else if (args.PropertyName == nameof(SelectPriceData))
                {
                    if (SelectPriceData == null && selectPriceDataCache != null) SelectPriceData = selectPriceDataCache;

                    else if (SelectPriceData != null) selectPriceDataCache = SelectPriceData;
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
        private DateTimeOffset? contrastDate = DateTime.Now.AddDays(-1);
        [ObservableProperty]
        private MultipleSeachDateType dateType = MultipleSeachDateType.Month;
        [ObservableProperty]
        private PriceData? selectPriceData;
        public ObservableCollection<MultipleShopStatistics> StatisticsData { get; set; } = new ObservableCollection<MultipleShopStatistics>();

        [RelayCommand]
        private async Task CopyContrast(Visual visual)
        {
            if (!this.ContrastDate.HasValue) return;
            await CopyData(visual, this.ContrastDate.Value.ToString("MM-dd"), p => p.History.HasValue ? p.History.Value : 0);
        }

        private async Task CopyData(Visual visual, string title, Func<PriceData, double> func)
        {
            var weekConverter = new DateToWeekConverter();
            if (visual == null) return;


            var sb = new StringBuilder();
            sb.Append($"{title}\t");
            for (var i = this.SeachStartDate; i <= this.SeachEndDate; i = i.AddDays(1))
            {
                sb.Append($"{i.ToString("MM-dd")}\t");
            }
            sb.AppendLine();


            sb.Append("\t");
            for (var i = this.SeachStartDate; i <= this.SeachEndDate; i = i.AddDays(1))
            {
                sb.Append($"{weekConverter.Convert(i, default, default, default)}\t");
            }
            sb.AppendLine();
            foreach (var shop in this.StatisticsData)
            {
                var innerSb = new StringBuilder();
                innerSb.Append($"{shop.ShopName}\t");
                for (DateTimeOffset i = this.SeachStartDate; i <= SeachEndDate; i = i.AddDays(1))
                {
                    var price = shop.Prices.FirstOrDefault(p => p.Date == i);
                    if (price == null)
                    {
                        innerSb.Append("0");
                    }
                    else
                    {
                        innerSb.Append(func(price).ToString());
                    }
                    innerSb.Append("\t");
                }
                sb.AppendLine(innerSb.ToString());
            }

            await TopLevel.GetTopLevel(visual)?.Clipboard?.SetTextAsync(sb.ToString());
            NotificationManager?.Show(new Avalonia.Controls.Notifications.Notification("提示", $"已粘贴数据{title}", NotificationType.Error));
        }
        [RelayCommand]
        private async Task CopyCurrent(Visual visual)
        {
            await CopyData(visual, this.SeachStartDate.ToString("MM-dd"), p => p.Value);
        }
        [RelayCommand]
        private async Task Export(Visual visual)
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var filePath = Path.Combine(desktop, $"{DateTime.Now.ToString("yy-MM-dd-HH")}.xls");


            var topLevel = TopLevel.GetTopLevel(visual);
            if (topLevel == null) return;



            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "保存 Excel 文件",
                SuggestedFileName = $"{DateTime.Now.ToString("yy-MM-dd-HH")}竞价.xlsx",
                DefaultExtension = ".xlsx",
                ShowOverwritePrompt = true,
                FileTypeChoices = GetExcelFileTypes()
            });




            CreateSheetAndCell_BaseOne(file?.Path?.LocalPath);
        }


        // 获取 Excel 文件类型过滤器
        private List<FilePickerFileType> GetExcelFileTypes()
        {
            return new List<FilePickerFileType>
        {
            new FilePickerFileType("Excel 工作簿 (*.xlsx)")
            {
                Patterns = new[] { "*.xlsx" },
                MimeTypes = new[] {
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                }
            },
            new FilePickerFileType("Excel 97-2003 工作簿 (*.xls)")
            {
                Patterns = new[] { "*.xls" },
                MimeTypes = new[] {
                    "application/vnd.ms-excel"
                }
            },
            new FilePickerFileType("所有文件 (*.*)")
            {
                Patterns = new[] { "*.*" }
            }
        };
        }
        private void GenarateData(ISheet sheet, Dictionary<Type, ICellStyle> cellStyles, Func<DateTimeOffset?> headerDate, Action<PriceData, ICell, int, int> cellValue, ref int rowIndex)
        {
            var colInex = 0;

            var row = sheet.CreateRow(rowIndex++);
            var cell = row.CreateCell(colInex++);

            var dateToWeekConverter = new DateToWeekConverter();
            var hd = headerDate();
            if (hd.HasValue)
                cell.SetCellValue(hd.Value.ToString("yyyy/MM/dd"));//1
            ICellStyle? deteCellStyle = null;
            ICellStyle? numberCellStyle = null;
            ICellStyle? stringCellStyle = null;
            if (cellStyles.ContainsKey(typeof(DateTimeOffset))) deteCellStyle = cellStyles[typeof(DateTimeOffset)];
            if (cellStyles.ContainsKey(typeof(double))) numberCellStyle = cellStyles[typeof(double)];
            if (cellStyles.ContainsKey(typeof(string))) stringCellStyle = cellStyles[typeof(string)];


            //日期
            for (int i = 0; i < Dates.Count; i++)
            {
                var date = Dates[i];
                cell = row.CreateCell(colInex++);

                if (deteCellStyle != null)
                    cell.CellStyle = deteCellStyle;
                cell.SetCellValue(date.ToString("yyyy/MM/dd"));
            }
            //周
            colInex = 1;
            row = sheet.CreateRow(rowIndex++);
            for (int i = 0; i < Dates.Count; i++)
            {
                var date = Dates[i];
                cell = row.CreateCell(colInex++);
                cell.CellStyle = stringCellStyle;
                cell.SetCellValue(dateToWeekConverter.Convert(date, default, default, default)?.ToString());
            }
            //数据
            foreach (var StatisticsDataItem in StatisticsData)
            {
                //店铺名
                colInex = 0;
                row = sheet.CreateRow(rowIndex);
                cell = row.CreateCell(colInex++);
                cell.CellStyle = stringCellStyle;
                cell.SetCellValue(StatisticsDataItem.ShopName);
                //价格
                foreach (var date in Dates)
                {
                    cell = row.CreateCell(colInex);

                    if (numberCellStyle != null)
                        cell.CellStyle = numberCellStyle;


                    var priceData = StatisticsDataItem.Prices.FirstOrDefault(i => i.Date == date);
                    if (priceData == null) continue;

                    cellValue(priceData, cell, rowIndex, colInex);
                    colInex++;

                }
                rowIndex++;
            }
        }

        public static string IndexToColumnLetter(int columnIndex)
        {
            if (columnIndex < 0)
                throw new ArgumentException("列索引不能为负数", nameof(columnIndex));

            columnIndex++; // 转换为1-based

            string columnName = "";

            while (columnIndex > 0)
            {
                int remainder = (columnIndex - 1) % 26;
                columnName = (char)('A' + remainder) + columnName;
                columnIndex = (columnIndex - 1) / 26;
            }

            return columnName;
        }
        private void CreateSheetAndCell_BaseOne(string filePathAndName)
        {
            if (string.IsNullOrEmpty(filePathAndName)) return;

            var intervalRowNum = 2;//

            IWorkbook workbook;
            string fileExt = Path.GetExtension(filePathAndName).ToLower();
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(); } else if (fileExt == ".xls") { workbook = new HSSFWorkbook(); } else { workbook = null; }
            ICellStyle style = workbook.CreateCellStyle();
            IFont font = workbook.CreateFont();
            font.FontName = "微软雅黑";



            ICellStyle dateStyle = workbook.CreateCellStyle();
            dateStyle.DataFormat = workbook.CreateDataFormat().GetFormat("yyyy-mm-dd");
            dateStyle.Alignment = HorizontalAlignment.Center;  // 水平居中


            ICellStyle numberStyle = workbook.CreateCellStyle();
            numberStyle.DataFormat = workbook.CreateDataFormat().GetFormat("0");
            numberStyle.Alignment = HorizontalAlignment.Center;  // 水平居中

            ICellStyle stringStyle = workbook.CreateCellStyle();
            stringStyle.WrapText = true;
            stringStyle.Alignment = HorizontalAlignment.Center;  // 水平居中

            var cellStyles = new Dictionary<Type, ICellStyle>
            {
                {typeof(DateTimeOffset) ,dateStyle},
                {typeof(double) ,numberStyle},
                {typeof(string) ,stringStyle},
            };



            ISheet sheet1 = workbook.CreateSheet("sheet1");

            sheet1.SetColumnWidth(0, 25 * 256);

            for (int i = 0; i < Dates.Count; i++)
            {
                sheet1.SetColumnWidth(i + 1, 15 * 256);  // 第2列宽度为15个字符
            }


            int rowINdex = 0;
            GenarateData(sheet1, cellStyles, () => ContrastDate.Value, (p, c, ri, ci) =>
            {
                if (p.History.HasValue)
                    c.SetCellValue(p.History.Value);
            }, ref rowINdex);
            rowINdex = rowINdex + intervalRowNum;
            GenarateData(sheet1, cellStyles, () => SeachStartDate, (p, c, ri, ci) =>
            {
                c.SetCellValue(p.Value);
            }, ref rowINdex);
            rowINdex = rowINdex + intervalRowNum;
            GenarateData(sheet1, cellStyles, () => SeachStartDate, (p, c, ri, ci) =>
            {
                var colLetter = IndexToColumnLetter(ci);
                var formula = $"{colLetter}{ri - 2 - intervalRowNum - Tools.GlobalData.HotelIds.Length + 1}-{colLetter}{ri - 2 * 2 - intervalRowNum * 2 - Tools.GlobalData.HotelIds.Length * 2 + 1}";
                c.SetCellFormula(formula);
            }, ref rowINdex);




            //写入文件
            try
            {

                using (FileStream file = new FileStream(filePathAndName, FileMode.Create))
                {
                    workbook.Write(file);
                }
            }
            catch (Exception e)
            {
                ApplicationUtil.ShowDialog($"写入文件失败:{e.Message}");
            }

        }

        [RelayCommand]
        private async Task Seach()
        {


            foreach (var item in StatisticsData)
            {
                item.Prices.Clear();
            }

            try
            {
                var cookie = await App.GetCookieValueXC();
                if (string.IsNullOrEmpty(cookie))
                {
                    ApplicationUtil.ShowDialog("请更新登录凭证 3FE105195834", "携程登录网页", "https://passport.ctrip.com/user/login?BackUrl=https%3A%2F%2Fwww.ctrip.com%2F#ctm_ref=c_ph_login_buttom");
                    return;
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

                List<ShopPriceData> historyData = new List<ShopPriceData>();
                if (ContrastDate.HasValue)
                {
                    var contrastDate = new DateTimeOffset(ContrastDate.Value.Year, ContrastDate.Value.Month, ContrastDate.Value.Day, 0, 0, 0, ContrastDate.Value.Offset);
                    var seachStart = new DateTimeOffset(SeachStartDate.Year, SeachStartDate.Month, SeachStartDate.Day, 0, 0, 0, SeachStartDate.Offset);
                    var seachEnd = new DateTimeOffset(SeachEndDate.Year, SeachEndDate.Month, SeachEndDate.Day, 0, 0, 0, SeachEndDate.Offset);

                    historyData = await GetHistoryDataAsync(seachStart, seachEnd, contrastDate);
                    if (historyData.Count == 0)
                    {
                        //本地库没有对比日期的快照，先按原定时任务的方式抓取并入库，再重新查询
                        await InsertShopPriceDataAsync(cookie, url);
                        historyData = await GetHistoryDataAsync(seachStart, seachEnd, contrastDate);
                    }
                }

                var tasks = Tools.GlobalData.HotelIds.Select(async item =>
                {
                    var requestData = requestJson.Replace("$hotelIds$", item.id);
                    HotelPriceData? hotelPriceData = null;
                    try
                    {
                        hotelPriceData = await HttpHelper.Post<HotelPriceData>(url, requestData, cookie);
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
                            ader.History = historyData.FirstOrDefault(i => i.ShopId == item.id && i.Date.Date == isd.Date)?.Price;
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

        /// <summary>
        /// 按对比日期从本地库读取价格数据（等价于原 XC/GetData 接口）
        /// </summary>
        private static async Task<List<ShopPriceData>> GetHistoryDataAsync(DateTimeOffset beginDate, DateTimeOffset endDate, DateTimeOffset contrastDate)
        {
            var result = new List<ShopPriceData>();
            await foreach (var item in DBTools.GetData(beginDate, endDate, contrastDate, contrastDate.AddDays(1)))
            {
                result.Add(item);
            }
            return result;
        }

        /// <summary>
        /// 抓取今天起一个月的酒店价格并写入本地库（原 WebApi 定时任务的逻辑）
        /// </summary>
        private static async Task InsertShopPriceDataAsync(string cookie, string url)
        {
            var requestFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RequestJson", "ctGetHotelPriceCalendar.json");
            if (!System.IO.File.Exists(requestFilePath)) return;

            var dateStart = DateTime.Today;
            var dateEnd = dateStart.AddMonths(1).AddDays(10);
            var requestJson = System.IO.File.ReadAllText(requestFilePath);
            requestJson = requestJson.Replace("$dateStart$", dateStart.ToString("yyyy-MM-dd")).Replace("$dateEnd$", dateEnd.ToString("yyyy-MM-dd"));

            var now = DateTimeOffset.Now;
            var insertDBdata = new System.Collections.Concurrent.ConcurrentBag<ShopPriceData>();
            var tasks = GlobalData.HotelIds.Select(async item =>
            {
                var requestData = requestJson.Replace("$hotelIds$", item.id);

                HotelPriceData? hotelPriceData = null;
                try
                {
                    hotelPriceData = await HttpHelper.Post<HotelPriceData>(url, requestData, cookie);
                }
                catch (Exception)
                {
                    return;
                }

                if (hotelPriceData?.Data?.PriceCalendarInfos == null) return;

                for (var isd = dateStart; isd < dateEnd; isd = isd.AddDays(1))
                {
                    var p = hotelPriceData.Data.PriceCalendarInfos.FirstOrDefault(i => i.Date == isd);
                    if (p != null && p.MinPriceValue.HasValue)
                    {
                        insertDBdata.Add(new ShopPriceData()
                        {
                            ShopName = item.name,
                            ShopId = item.id,
                            Date = isd,
                            InsertDate = now,
                            Price = p.MinPriceValue.Value
                        });
                    }
                }
            });
            await Task.WhenAll(tasks);

            foreach (var item in insertDBdata)
            {
                await DBTools.Add(item);
            }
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
                if (History == null || Value == 0 || History == 0) return null;
                return Value - History;
            }
        }
    }
}

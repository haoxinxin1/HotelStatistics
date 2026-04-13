using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.ResponseData;
using HotelStatistics.Tools;
using System;

namespace HotelStatistics.WebApi.Tools
{
    public  class DownloadData
    {
        public static ILogger<DownloadData>? _logger;

        public static async Task<ShopPriceData[]> DownloadXCData(string url,string requestJson, string hotelId,string hotelName)
        {
            var insertDBdata = new List<ShopPriceData>();
            var requestData = requestJson.Replace("$hotelIds$", hotelId);


            HotelPriceData? hotelPriceData = null;
            try
            {
                hotelPriceData = await HttpHelper.Post<HotelPriceData>(url, requestData, ApplicationData.CookieXieCheng.ToString());
            }
            catch (Exception ex)
            {
                _logger?.LogError($"DownloadXCData 数据转换错误:{ex.Message} {{Now}}", DateTime.Now);
                return Array.Empty<ShopPriceData>();
            }

            if (hotelPriceData == null || hotelPriceData.HtlSpiderActionErrorCode == 203)
            {

                _logger?.LogError("DownloadXCData 请更新登录凭证   {Now}", DateTime.Now);
                return Array.Empty<ShopPriceData>();
            }
            var now=DateTimeOffset.Now;
            if (hotelPriceData?.Data?.PriceCalendarInfos == null) return Array.Empty<ShopPriceData>();
            var toddy = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            for (var isd = toddy; isd < toddy.AddMonths(1).AddDays(10); isd = isd.AddDays(1))
            {
                var p = hotelPriceData.Data.PriceCalendarInfos.FirstOrDefault(i => i.Date == isd);
                if (p != null && p.MinPriceValue.HasValue)
                {
                    insertDBdata.Add(new ShopPriceData()
                    {
                        ShopName = hotelName,
                        ShopId = hotelId,
                        Date = isd,
                        InsertDate = now,
                        Price = p.MinPriceValue.Value
                    });
                }
            }
            return insertDBdata.ToArray();
        }
    }
}

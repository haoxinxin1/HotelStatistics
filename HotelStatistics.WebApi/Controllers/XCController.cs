using HotelStatistics.Tools;
using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.ResponseData;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HotelStatistics.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class XCController : ControllerBase
    {
        private readonly ILogger<XCController> _logger;

        public XCController(ILogger<XCController> logger)
        {
            _logger = logger;
        }
        //[HttpPost("Login")]
        //[RequestSizeLimit(100 * 1024 * 1024)] // 100MB
        //public ResponseData Login([FromBody] string token)
        //{
        //    ApplicationData.CookieValueXC = token;
        //    _logger.LogInformation(DateTime.Now.ToString()+"\t"+ ApplicationData.CookieValueXC);
        //    return ResponseData.Success(ApplicationData.CookieValueXC);
        //}

        [HttpGet("GetData")]
        public async Task<ResponseData> GetData([FromQuery] DateTimeOffset SeachStartDate, [FromQuery] DateTimeOffset SeachEndDate, [FromQuery] DateTimeOffset ContrastDate)
        {
            List<ShopPriceData> historyData = new List<ShopPriceData>();

            var historyDataQuery = DBTools.GetData(SeachStartDate, SeachEndDate, ContrastDate, ContrastDate.AddDays(1));
            var en = historyDataQuery.GetAsyncEnumerator();
            while (await en.MoveNextAsync())
            {
                historyData.Add(en.Current);
            }
            return ResponseData<List<ShopPriceData>>.Success(historyData);
        }

        [HttpGet("GetRealtimeData")]
        public async Task<ResponseData> RealtimeData([FromQuery] DateTimeOffset SeachStartDate, [FromQuery] DateTimeOffset SeachEndDate, [FromQuery]string hotelIds)
        {
            var url = "https://m.ctrip.com/restapi/soa2/28820/ctGetHotelPriceCalendar?_fxpcqlniredt=09031056217259711651&x-traceID=09031056217259711651-1774439245637-1726504";

            var requestFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RequestJson", "ctGetHotelPriceCalendar.json");
            if (!System.IO.File.Exists(requestFilePath))
            {
                return ResponseData.Failed($"服务器端未找到请求体文件ctGetHotelPriceCalendar.json！");
            }
            var requestJson = System.IO.File.ReadAllText(requestFilePath);
            requestJson = requestJson.Replace("$dateStart$", SeachStartDate.ToString("yyyy-MM-dd")).Replace("$dateEnd$", SeachEndDate.ToString("yyyy-MM-dd"));

            var requestData = requestJson.Replace("$hotelIds$", hotelIds);
            HotelPriceData? hotelPriceData = null;
            try
            {
                hotelPriceData = await HttpHelper.Post<HotelPriceData>(url, requestData, ApplicationData.CookieXieCheng.ToString());
            }
            catch (Exception ex)
            {
                return ResponseData.Failed($"数据转换错误:{ex.Message}");
            }

            if (hotelPriceData == null || hotelPriceData.HtlSpiderActionErrorCode == 203)
            {
                return ResponseData.Failed("请更新登录凭证  A2EF08034620");
            }
            //DBTools.Add()



            return ResponseData<HotelPriceData>.Success(hotelPriceData);

        }

    }
}

using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.ResponseData;
using HotelStatistics.WebApi.Utils;
using Microsoft.AspNetCore.Mvc;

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

            var historyDataQuery = DBConnectionTools.GetData(SeachStartDate, SeachEndDate, ContrastDate, ContrastDate.AddDays(1));
            var en = historyDataQuery.GetAsyncEnumerator();
            while (await en.MoveNextAsync())
            {
                historyData.Add(en.Current);
            }
            return ResponseData<List<ShopPriceData>>.Success(historyData);
        }

    }
}

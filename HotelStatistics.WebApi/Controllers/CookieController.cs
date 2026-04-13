using HotelStatistics.Tools;
using HotelStatistics.Tools.ResponseData;
using HotelStatistics.WebApi.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HotelStatistics.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CookieController : ControllerBase
    {
        private readonly ILogger<CookieController> _logger;
        private readonly IHubContext<NotificationLoginHub> hubContext;

        public CookieController(ILogger<CookieController> logger,
        IHubContext<NotificationLoginHub> hubContext)
        {
            _logger = logger;
            this.hubContext = hubContext;
        }
        [HttpPost("ctrip")]
        public async Task<ResponseData> Write([FromBody] HotelStatistics.Tools.Model.CookieData[] cookies)
        {

            foreach (var item in cookies)
            {
                item.GroupName = CookieMange.CTRIPURL;
            }
            await DBTools.AddCookies(cookies);

            ApplicationData.CookieCtrip.Clear();
            foreach (var item in cookies.ToArray())
            {
                ApplicationData.CookieCtrip.Add(item);
            }

            var cookieCtripIsExpired = await ApplicationData.CookieCtrip.IsExpired();
            var cookieXieChengIsExpired = await ApplicationData.CookieXieCheng.IsExpired();

            var c = new bool[] { cookieCtripIsExpired, cookieXieChengIsExpired }.Where(i => !i).Count();
            await hubContext.Clients.All.SendAsync("ReceiveMessageIsExpiredCount", c);

            if (cookieCtripIsExpired)
                return ResponseData.Success();
            else return ResponseData.Failed();
        }
        [HttpGet("ctrip")]
        public async Task<ResponseData> GetCtrip()
        {



            if (await ApplicationData.CookieCtrip.IsExpired()) return ResponseData<string>.Success(ApplicationData.CookieCtrip.ToString());
            return ResponseData.Failed();
        }

        [HttpPost("xiecheng")]
        public async Task<ResponseData> WriteXC([FromBody] HotelStatistics.Tools.Model.CookieData[] cookies)
        {

            foreach (var item in cookies)
            {
                item.GroupName = CookieMange.XieChengURL;
            }

            await DBTools.AddCookies(cookies);

            ApplicationData.CookieXieCheng.Clear();
            foreach (var item in cookies.ToArray())
            {
                ApplicationData.CookieXieCheng.Add(item);
            }
            var cookieCtripIsExpired = await ApplicationData.CookieCtrip.IsExpired();
            var cookieXieChengIsExpired = await ApplicationData.CookieXieCheng.IsExpired();

            var c = new bool[] { cookieCtripIsExpired, cookieXieChengIsExpired }.Where(i => !i).Count();
            await hubContext.Clients.All.SendAsync("ReceiveMessageIsExpiredCount", c);

            if (cookieXieChengIsExpired)
                return ResponseData.Success();
            else return ResponseData.Failed();
        }
        [HttpGet("xiecheng")]
        public async Task<ResponseData> GetCtripXC()
        {
            if (await ApplicationData.CookieXieCheng.IsExpired()) return ResponseData<string>.Success(ApplicationData.CookieXieCheng.ToString());
            return ResponseData.Failed();
        }
    }
}

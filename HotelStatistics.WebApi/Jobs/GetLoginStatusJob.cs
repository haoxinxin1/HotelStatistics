using HotelStatistics.Tools;
using HotelStatistics.WebApi.Hubs;
using Microsoft.AspNetCore.SignalR;
using Quartz;

namespace HotelStatistics.WebApi.Jobs
{
    [DisallowConcurrentExecution] // 防止并发执行
    public class GetLoginStatusJob : IJob
    {
        private readonly ILogger<GetLoginStatusJob> _logger;
        IHubContext<NotificationLoginHub> hubContext;
        public GetLoginStatusJob(ILogger<GetLoginStatusJob> logger, IHubContext<NotificationLoginHub> hubContext)
        {
            _logger = logger;
            this.hubContext = hubContext;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            var cookieCtripIsExpired = await ApplicationData.CookieCtrip.IsExpired();
            var cookieXieChengIsExpired = await ApplicationData.CookieXieCheng.IsExpired();

            var c = new bool[] { cookieCtripIsExpired , cookieXieChengIsExpired }.Where(i=>!i).Count();
            await hubContext.Clients.All.SendAsync("ReceiveMessageIsExpiredCount",c);
        }
    }
}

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
            var round = new Random();
           
            await hubContext.Clients.All.SendAsync("ReceiveMessage", "1", round.Next(0, 2));
        }
    }
}

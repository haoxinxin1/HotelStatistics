using Microsoft.AspNetCore.SignalR;

namespace HotelStatistics.WebApi.Hubs
{
    public class NotificationLoginHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();

            var cookieCtripIsExpired = await ApplicationData.CookieCtrip.IsExpired();
            var cookieXieChengIsExpired = await ApplicationData.CookieXieCheng.IsExpired();

            var c = new bool[] { cookieCtripIsExpired, cookieXieChengIsExpired }.Where(i => !i).Count();
            await Clients.All.SendAsync("ReceiveMessageIsExpiredCount", c);
        }

        // 客户端断开连接时触发
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }

        public async Task Ping(string userId)
        {
            // 向所有连接的客户端发送消息
            await Clients.Caller.SendAsync("Ping", userId);
        }
    }
}

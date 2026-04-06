using Microsoft.AspNetCore.SignalR;

namespace HotelStatistics.WebApi.Hubs
{
    public class NotificationLoginHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        // 客户端断开连接时触发
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
            var cookieCtripIsExpired = await ApplicationData.CookieCtrip.IsExpired();
            var cookieXieChengIsExpired = await ApplicationData.CookieXieCheng.IsExpired();

            var c = new bool[] { cookieCtripIsExpired, cookieXieChengIsExpired }.Where(i => !i).Count();
            await Clients.All.SendAsync("ReceiveMessageIsExpiredCount", c);
        }
    }
}

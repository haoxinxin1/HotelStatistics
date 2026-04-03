using Microsoft.AspNetCore.SignalR;

namespace HotelStatistics.WebApi.Hubs
{
    public class NotificationLoginHub : Hub
    {
        public async Task SendMessageToAll(string user, string message)
        {
            // 向所有连接的客户端发送消息
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }// 客户端连接时触发
        public override async Task OnConnectedAsync()
        {
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        // 客户端断开连接时触发
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}

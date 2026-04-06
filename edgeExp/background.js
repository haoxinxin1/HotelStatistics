importScripts('signalr.min.js');

const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5093/notificationLoginHub")
    .withAutomaticReconnect() // .NET 8 支持自动重连策略
    .build();
connection.onreconnecting((error) => {
    console.log("连接断开，正在尝试重连...", error);
});
connection.onreconnected((connectionId) => {
    console.log("重连成功，新连接ID:", connectionId);
});
connection.onclose(() => {
    console.log("连接已关闭。");
});
connection.on("ReceiveMessageIsExpiredCount", (c) => {
    console.log(`c: ${c}`);
     chrome.action.setBadgeText({
        text: String(c)
    });
});
connection.start();